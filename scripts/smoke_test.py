#!/usr/bin/env python3
"""Smoke checks for the Igromania clone.

Usage (local IIS certificate is self-signed):
    python scripts/smoke_test.py --base-url https://igromania.local --insecure --crawl
"""
import argparse
import json
import re
import ssl
import sys
import urllib.error
import urllib.request
import xml.etree.ElementTree as ET


class Checks:
    def __init__(self, base_url, insecure):
        self.base = base_url.rstrip("/")
        self.context = ssl._create_unverified_context() if insecure else ssl.create_default_context()
        self.failures = []
        self.count = 0

    def get(self, path_or_url, timeout=60, method=None, headers=None):
        url = path_or_url if path_or_url.startswith("http") else self.base + path_or_url
        all_headers = {"User-Agent": "igromania-smoke/1.0"}
        if headers:
            all_headers.update(headers)
        request = urllib.request.Request(url, headers=all_headers, method=method)
        try:
            with urllib.request.urlopen(request, timeout=timeout, context=self.context) as response:
                return response.status, response.headers, response.read()
        except urllib.error.HTTPError as error:
            return error.code, error.headers, error.read()

    def check(self, path, expected=200):
        self.count += 1
        status, _, body = self.get(path)
        ok = status == expected
        print(("PASS" if ok else "FAIL"), status, path, len(body), "bytes")
        if not ok:
            self.failures.append(f"{path}: expected {expected}, got {status}")
        return status, body

    def check_contains(self, path, needle, expected=200):
        status, body = self.check(path, expected)
        if needle.encode("utf-8") not in body:
            self.count += 1
            self.failures.append(f"{path}: response does not contain {needle!r}")
            print("FAIL missing", needle, "in", path)
        return body

    def crawl_sitemap(self):
        status, body = self.check("/sitemap.xml")
        if status != 200:
            return
        root = ET.fromstring(body)
        ns = {"s": "http://www.sitemaps.org/schemas/sitemap/0.9"}
        children = [item.text for item in root.findall("s:sitemap/s:loc", ns)]
        self.count += 1
        if len(children) != 8:
            self.failures.append(f"sitemap index: expected 8 children, got {len(children)}")
            print("FAIL sitemap index children", len(children))
        urls = []
        for child in children:
            status, child_body = self.check(child)
            if status != 200:
                continue
            child_root = ET.fromstring(child_body)
            locs = [item.text for item in child_root.findall("s:url/s:loc", ns)]
            print("  sitemap", child.rsplit("/", 1)[-1], "urls:", len(locs))
            urls.extend(locs)
        # Every URL in the generated sitemap must resolve without an error.
        checked = 0
        for url in sorted(set(urls)):
            checked += 1
            status, _, _ = self.get(url)
            if status not in (200, 301, 308):
                self.failures.append(f"sitemap URL {url}: status {status}")
                print("FAIL sitemap url", status, url)
        self.count += 1
        print("crawled", checked, "unique sitemap URLs; failures so far:", len(self.failures))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--base-url", default="https://igromania.local")
    parser.add_argument("--insecure", action="store_true")
    parser.add_argument("--crawl", action="store_true")
    args = parser.parse_args()
    checks = Checks(args.base_url, args.insecure)

    checks.check("/")
    for path in ("/news/", "/articles/", "/reviews/", "/games/"):
        body = checks.check_contains(path, "listing-card")
        if path in ("/news/", "/articles/", "/reviews/"):
            cards = body.count(b'class="listing-card"')
            print(" ", path, "cards:", cards)
            checks.count += 1
            if cards != 18:
                checks.failures.append(f"{path}: expected 18 cards, got {cards}")
    checks.check("/news/?page=2")
    checks.check("/news/?page=0", expected=400)
    checks.check("/news/?page=nope", expected=400)
    checks.check("/reviews/?rating=high")
    checks.check("/search/?q=GTA")
    checks.check("/search/")
    _, discovery_body = checks.check("/api/headless/v1")
    checks.check("/api/headless/v1/news?page=1&pageSize=5")
    checks.check("/api/headless/v1/news?page=0", expected=400)
    checks.check("/api/headless/v1/news/1", expected=404)
    checks.check_contains("/robots.txt", "Sitemap:")
    checks.check_contains("/rss/yandex.rss", "<rss")
    checks.check_contains("/sitemap.xml", "<sitemapindex")

    checks.count += 1
    discovery = json.loads(discovery_body.decode("utf-8"))
    if discovery.get("openApi") != "/api/headless/v1/openapi.json":
        checks.failures.append("discovery: missing openApi link")
        print("FAIL discovery: missing openApi link")

    status, spec_body = checks.check("/api/headless/v1/openapi.json")
    checks.count += 1
    try:
        spec = json.loads(spec_body.decode("utf-8"))
        ok = status == 200 and spec.get("openapi") == "3.0.3" and len(spec.get("paths", {})) >= 18
    except json.JSONDecodeError:
        ok = False
    print(("PASS" if ok else "FAIL"), "OpenAPI 3.0.3 with paths")
    if not ok:
        checks.failures.append("OpenAPI spec is missing or invalid")

    origin = "https://example.org"
    checks.count += 1
    status, cors_headers, _ = checks.get(
        "/api/headless/v1/news?pageSize=1",
        headers={"Origin": origin},
    )
    ok = (
        status == 200
        and cors_headers.get("Access-Control-Allow-Origin") == "*"
        and "X-Total-Count" in (cors_headers.get("Access-Control-Expose-Headers") or "")
    )
    print(("PASS" if ok else "FAIL"), "CORS GET", origin)
    if not ok:
        checks.failures.append("CORS GET headers are missing")

    checks.count += 1
    status, preflight_headers, _ = checks.get(
        "/api/headless/v1/news",
        method="OPTIONS",
        headers={
            "Origin": origin,
            "Access-Control-Request-Method": "GET",
            "Access-Control-Request-Headers": "content-type",
        },
    )
    ok = (
        status == 204
        and preflight_headers.get("Access-Control-Allow-Origin") == "*"
        and "GET" in (preflight_headers.get("Access-Control-Allow-Methods") or "")
    )
    print(("PASS" if ok else "FAIL"), "CORS OPTIONS", origin)
    if not ok:
        checks.failures.append("CORS preflight failed")

    checks.count += 1
    status, home_headers, _ = checks.get("/", headers={"Origin": origin})
    ok = status == 200 and home_headers.get("Access-Control-Allow-Origin") is None
    print(("PASS" if ok else "FAIL"), "CORS disabled for non-API routes")
    if not ok:
        checks.failures.append("CORS headers leaked to non-API route")

    for kind, expected_type in (("news", "NewsArticle"), ("articles", "Article"), ("reviews", "Review")):
        status, sitemap_body = checks.check(f"/sitemap-{kind}.xml")
        if status != 200:
            continue
        location = re.search(r"<loc>(.*?)</loc>", sitemap_body.decode("utf-8"))
        if location is None:
            checks.failures.append(f"/sitemap-{kind}.xml: no <loc> entries")
            continue
        status, html = checks.check(location.group(1))
        checks.count += 1
        ok = status == 200 and b"application/ld+json" in html and expected_type.encode("ascii") in html
        print(("PASS" if ok else "FAIL"), "JSON-LD", expected_type, "in", location.group(1))
        if not ok:
            checks.failures.append(f"{location.group(1)}: missing {expected_type} JSON-LD")

    if args.crawl:
        checks.crawl_sitemap()

    print("checks:", checks.count, "failures:", len(checks.failures))
    for failure in checks.failures:
        print(" -", failure)
    return 1 if checks.failures else 0


if __name__ == "__main__":
    sys.exit(main())
