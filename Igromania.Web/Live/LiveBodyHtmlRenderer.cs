using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Igromania.Web.Live;

/// <summary>
/// Converts the live API's content blocks (a small Markdown dialect plus media blocks)
/// into the HTML rendered by the news, review and article templates.
/// </summary>
public static class LiveBodyHtmlRenderer
{
    public static string Render(LiveMaterial material) =>
        Render(material?.Content?.Data);

    public static string Render(IReadOnlyList<LiveBlock> blocks)
    {
        if (blocks is null || blocks.Count == 0)
        {
            return string.Empty;
        }

        var output = new List<string>();
        foreach (LiveBlock block in blocks)
        {
            string html = block.Type switch
            {
                "text" => RenderText(GetString(block.Data, "text")),
                "html" => RenderRawHtml(GetString(block.Data, "html")),
                "image" => RenderImage(block.Data),
                "gallery" => RenderGallery(block.Data),
                "embed" => RenderEmbed(block.Data),
                _ => string.Empty
            };
            if (string.IsNullOrWhiteSpace(html) is false)
            {
                output.Add(html);
            }
        }

        return string.Join("\n", output);
    }

    private static string RenderText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        text = text.Replace("\r\n", "\n").Replace('\r', '\n');
        text = Regex.Replace(text, "<!--.*?-->", string.Empty, RegexOptions.Singleline);
        string[] lines = text.Split('\n');
        var output = new StringBuilder();
        var paragraph = new List<string>();
        var quote = new List<string>();
        string listKind = null;

        void FlushParagraph()
        {
            if (paragraph.Count > 0)
            {
                output.Append("<p>")
                    .Append(RenderInline(string.Join(" ", paragraph).Trim()))
                    .Append("</p>");
                paragraph.Clear();
            }
        }

        void FlushQuote()
        {
            if (quote.Count > 0)
            {
                output.Append("<blockquote>")
                    .Append(RenderInline(string.Join(" ", quote)))
                    .Append("</blockquote>");
                quote.Clear();
            }
        }

        void FlushList()
        {
            if (listKind is not null)
            {
                output.Append("</").Append(listKind).Append('>');
                listKind = null;
            }
        }

        foreach (string line in lines)
        {
            string stripped = line.Trim();
            if (stripped.Length == 0)
            {
                FlushParagraph();
                FlushList();
                FlushQuote();
                continue;
            }

            Match heading = Regex.Match(stripped, @"^(#{1,6})\s+(.*)$");
            if (heading.Success)
            {
                FlushParagraph();
                FlushList();
                FlushQuote();
                int level = Math.Min(6, heading.Groups[1].Value.Length + 1);
                output.Append("<h").Append(level).Append('>')
                    .Append(RenderInline(heading.Groups[2].Value))
                    .Append("</h").Append(level).Append('>');
                continue;
            }

            Match bullet = Regex.Match(stripped, @"^[*-]\s+(.*)$");
            Match ordered = Regex.Match(stripped, @"^\d+\.\s+(.*)$");
            if (bullet.Success || ordered.Success)
            {
                FlushParagraph();
                FlushQuote();
                string kind = bullet.Success ? "ul" : "ol";
                if (listKind != kind)
                {
                    FlushList();
                    output.Append('<').Append(kind).Append('>');
                    listKind = kind;
                }

                string item = bullet.Success ? bullet.Groups[1].Value : ordered.Groups[1].Value;
                output.Append("<li>").Append(RenderInline(item)).Append("</li>");
                continue;
            }

            Match quoted = Regex.Match(stripped, @"^>\s?(.*)$");
            if (quoted.Success)
            {
                FlushParagraph();
                FlushList();
                quote.Add(quoted.Groups[1].Value);
                continue;
            }

            FlushList();
            FlushQuote();
            paragraph.Add(line);
        }

        FlushParagraph();
        FlushList();
        FlushQuote();
        return "<div style=\"text-align:left\" class=\"TextContent_text__BydqR\">"
            + output + "</div>";
    }

    private static string RenderInline(string source)
    {
        string text = WebUtility.HtmlDecode(source ?? string.Empty);
        var output = new StringBuilder();
        var i = 0;
        while (i < text.Length)
        {
            int openBracket = text.IndexOf('[', i);
            if (openBracket < 0)
            {
                output.Append(Emphasis(Escape(text[i..])));
                break;
            }

            int closeBracket = text.IndexOf("](", openBracket + 1, StringComparison.Ordinal);
            if (closeBracket < 0 || text.IndexOf('\n', openBracket, closeBracket - openBracket) >= 0)
            {
                output.Append(Emphasis(Escape(text[i..(openBracket + 1)])));
                i = openBracket + 1;
                continue;
            }

            int p = closeBracket + 2;
            int depth = 1;
            while (p < text.Length && depth > 0)
            {
                if (text[p] == '(')
                {
                    depth++;
                }
                else if (text[p] == ')')
                {
                    depth--;
                }

                p++;
            }

            if (depth > 0)
            {
                output.Append(Emphasis(Escape(text[i..(openBracket + 1)])));
                i = openBracket + 1;
                continue;
            }

            string url = text.Substring(closeBracket + 2, p - closeBracket - 3).Trim();
            string label = text.Substring(openBracket + 1, closeBracket - openBracket - 1);
            if (url.Length == 0)
            {
                output.Append(Emphasis(Escape(text[i..p])));
                i = p;
                continue;
            }

            output.Append(Emphasis(Escape(text[i..openBracket])));
            output.Append("<a href=\"").Append(Escape(url)).Append("\">")
                .Append(Emphasis(Escape(label))).Append("</a>");
            i = p;
        }

        return output.ToString();
    }

    private static string Emphasis(string text)
    {
        text = Regex.Replace(text, @"\*\*(.+?)\*\*", "<strong>$1</strong>", RegexOptions.Singleline);
        text = Regex.Replace(text, @"(?<!\*)\*([^*\n]+)\*(?!\*)", "<em>$1</em>");
        return text;
    }

    private static string Escape(string value) => WebUtility.HtmlEncode(value ?? string.Empty);

    private static string RenderRawHtml(string html) => string.IsNullOrWhiteSpace(html)
        ? string.Empty
        : "<div class=\"embed-html\">" + html + "</div>";

    private static string RenderImage(JsonElement data)
    {
        JsonElement file = GetObject(data, "file");
        string src = GetString(file, "_url");
        if (string.IsNullOrWhiteSpace(src))
        {
            src = GetString(file, "url");
        }

        if (string.IsNullOrWhiteSpace(src))
        {
            return string.Empty;
        }

        string caption = GetString(data, "caption");
        if (string.IsNullOrWhiteSpace(caption))
        {
            caption = GetString(data, "_caption");
        }

        var output = new StringBuilder();
        output.Append("<figure class=\"ImageContent_image__kH_fr ImageContent_fullWidth__zhvrN\" style=\"margin:24px 0\">");
        output.Append("<img src=\"").Append(Escape(src)).Append("\" alt=\"").Append(Escape(caption))
            .Append("\" loading=\"lazy\" style=\"max-width:100%;height:auto\" />");
        if (string.IsNullOrWhiteSpace(caption) is false)
        {
            output.Append("<figcaption>").Append(Escape(caption)).Append("</figcaption>");
        }

        output.Append("</figure>");
        return output.ToString();
    }

    private static string RenderGallery(JsonElement data)
    {
        JsonElement images = default;
        if (data.ValueKind == JsonValueKind.Object
            && data.TryGetProperty("_images", out images) is false || images.ValueKind != JsonValueKind.Array)
        {
            if (data.ValueKind == JsonValueKind.Object && data.TryGetProperty("images", out images) is false)
            {
                return string.Empty;
            }
        }

        if (images.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var html = new StringBuilder("<div class=\"gallery\">");
        foreach (JsonElement image in images.EnumerateArray())
        {
            if (image.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            html.Append("<figure style=\"margin:16px 0\"><img src=\"")
                .Append(Escape(image.GetString()))
                .Append("\" alt=\"\" loading=\"lazy\" style=\"max-width:100%;height:auto\" /></figure>");
        }

        html.Append("</div>");
        return html.ToString();
    }

    private static string RenderEmbed(JsonElement data)
    {
        string source = GetString(data, "source");
        string url = GetString(data, "url");
        if (string.IsNullOrWhiteSpace(url))
        {
            return string.Empty;
        }

        if (string.Equals(source, "youtube", StringComparison.OrdinalIgnoreCase))
        {
            return "<div class=\"embed-video\" style=\"margin:24px 0\"><iframe src=\""
                + Escape(url)
                + "\" width=\"100%\" height=\"500\" frameborder=\"0\" allow=\"accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture\" allowfullscreen></iframe></div>";
        }

        return "<p><a href=\"" + Escape(url) + "\">" + Escape(url) + "</a></p>";
    }

    private static JsonElement GetObject(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out JsonElement value)
        && value.ValueKind == JsonValueKind.Object
            ? value
            : default;

    private static string GetString(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out JsonElement value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;
}
