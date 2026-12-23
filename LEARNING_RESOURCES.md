# Ресурсы для изучения технологий проекта

Подборка бесплатных документации, видео и текстовых уроков для онбординга в проект «Игромания».
Ссылки проверялись 23.12.2026. Материалы на английском, если не указано иное.

Смежные документы проекта:

- [Техническое задание](docs/igromania-clone-spec.md) — что именно строим.
- [README](README.md) — как запустить и что уже работает.
- [HEADLESS_API.md](HEADLESS_API.md) — публичный API.
- [LEARNING.md](LEARNING.md) — отдельная подборка только по кешированию Umbraco.
- [CACHING.md](CACHING.md) — как кеш устроен в этом репозитории.

## Быстрый маршрут

1. **C# и .NET** — база языка и коллекций: [C# for Beginners](#1-c-и-платформа-net).
2. **ASP.NET Core** — MVC/Razor, DI, middleware: [ASP.NET Core 101](#2-aspnet-core-razor-di-и-middleware).
3. **Umbraco 18** — content types, шаблоны, content query: [официальный туториал](#3-umbraco-cms-18).
4. **SQL Server и T-SQL** — база данных и запросы: [видеокурс Microsoft](#4-sql-server-t-sql-и-dapper).
5. **HTTP API** — REST, OpenAPI, CORS: [материалы по API](#5-http-api-rest-openapi-и-cors).
6. **Безопасность** — Identity, OAuth/VK ID, CSRF/XSS: [раздел безопасности](#6-аутентификация-и-безопасность).
7. **Docker, nginx, Ansible, Actions** — [эксплуатация](#10-docker-nginx-ansible-и-github-actions).
8. **Кеш и тесты** — [кеширование](#9-кеширование-и-производительность), [тестирование](#11-тестирование-и-качество).

## 1. C# и платформа .NET

- **Документация:** [Руководство по C#](https://learn.microsoft.com/en-us/dotnet/csharp/) · [Tour of C#](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/) · [.NET: что это](https://learn.microsoft.com/en-us/dotnet/core/introduction).
- **Видео:** [C# for Beginners — 19 коротких выпусков](https://aka.ms/dotnet/beginnervideos/youtube/csharp) — Scott Hanselman и David Fowler, от Hello World до LINQ и ООП.
- **Текстовый урок:** [Get started with C# — Learning Path](https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-1/).
- **Практика на проекте:** [NewsViewModel.cs](Igromania.Web/ViewModels/News/NewsViewModel.cs), [ContentListingController.cs](Igromania.Web/Controllers/ContentListingController.cs) — обрати внимание на LINQ, nullable-аннотации и file-scoped namespaces.

## 2. ASP.NET Core: Razor, DI и middleware

- **Документация:** [ASP.NET Core docs](https://learn.microsoft.com/en-us/aspnet/core/?view=aspnetcore-11.0) · [Dependency Injection](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-11.0) · [Middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-11.0) · [Razor syntax](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor?view=aspnetcore-11.0).
- **Видео:** [ASP.NET Core 101 — плейлист из 13 выпусков](https://www.youtube.com/playlist?list=PLdo4fOcmZ0oW8nviYduHq7bmKode-p8Wy).
- **Текстовый урок:** [Создание первого MVC-приложения](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/start-mvc?view=aspnetcore-11.0).
- **Практика на проекте:** [Program.cs](Igromania.Web/Program.cs) — `AddScoped`/`AddSingleton`, `AddCors`, `UseWhen`, `MapControllers`; [Listing.cshtml](Igromania.Web/Views/Listing.cshtml) — Razor, partial, tag helpers.

## 3. Umbraco CMS 18

- **Документация:** [Umbraco CMS 18](https://docs.umbraco.com/umbraco-cms/18.latest/) · [Все туториалы](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/tutorials) · [Tutorial: Creating a Basic Website](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/tutorials/creating-a-basic-website/getting-started).
- **Видео:** [Umbraco Learning Base — официальный YouTube-канал](https://www.youtube.com/@UmbracoLearningBase) · [плейлист «Creating an Umbraco website»](https://www.youtube.com/playlist?list=PLgX62vUaGZsFBcq9eSJ_178rXgn82sJ-T). В роликах может отличаться версия интерфейса; сверяй с доками 18.latest.
- **Текст про кеш:** [LEARNING.md — подборка именно под этот проект](LEARNING.md) · [Umbraco Caching docs](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/caching).
- **Практика на проекте:** [HomeSchemaInitializer.cs](Igromania.Web/Cms/HomeSchemaInitializer.cs) — `INotificationAsyncHandler` и создание content types из кода; [NewsContentWriter.cs](Igromania.Web/Cms/NewsContentWriter.cs) — запись и публикация; [HeadlessContentService.cs](Igromania.Web/Headless/HeadlessContentService.cs) — `IPublishedContentQuery` и маппинг.

## 4. SQL Server, T-SQL и Dapper

- **Документация:** [SQL Server docs](https://learn.microsoft.com/en-us/sql/sql-server/) · [T-SQL tutorial](https://learn.microsoft.com/en-us/sql/t-sql/tutorial-writing-transact-sql-statements) · [Dapper — README и примеры](https://github.com/DapperLib/Dapper).
- **Видео:** [Programming Databases with T-SQL for Beginners — серия Microsoft Learn](https://learn.microsoft.com/en-us/shows/programming-databases-with-t-sql-for-beginners/).
- **Текст/практика:** [SQLBolt — интерактивные SQL-упражнения](https://sqlbolt.com/) · [Learn Dapper](https://www.learndapper.com/) · [How to Think Like the Engine — бесплатный видеокурс Brent Ozar](https://training.brentozar.com/p/how-to-think-like-the-engine).
- **Практика на проекте:** [CommentService.cs](Igromania.Web/Comments/CommentService.cs) — `IUmbracoDatabaseFactory`, SQL-параметры и маппинг строк; строка подключения в `appsettings.Development.json` (не коммитить).

## 5. HTTP API, REST, OpenAPI и CORS

- **Документация:** [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-11.0) · [OpenAPI в ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-11.0) · [CORS в ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-11.0).
- **Видео:** [ASP.NET Core 101](https://www.youtube.com/playlist?list=PLdo4fOcmZ0oW8nviYduHq7bmKode-p8Wy) — контроллеры, маршруты, JSON.
- **Текст:** [Создание Web API](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-11.0) · [Спецификация OpenAPI 3.0.3](https://spec.openapis.org/oas/v3.0.3.html) · [Swagger UI](https://github.com/swagger-api/swagger-ui) · [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS).
- **Практика на проекте:** [HeadlessContentApiController.cs](Igromania.Web/Controllers/Api/HeadlessContentApiController.cs), [HeadlessDiscoveryApiController.cs](Igromania.Web/Controllers/Api/HeadlessDiscoveryApiController.cs) и [HEADLESS_API.md](HEADLESS_API.md).

## 6. Аутентификация и безопасность

- **Документация:** [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-11.0) · [Antiforgery / CSRF](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-11.0) · [OWASP Top 10](https://owasp.org/www-project-top-ten/).
- **Видео:** [OWASP YouTube-канал](https://www.youtube.com/@owaspglobal) — доклады и разборы уязвимостей.
- **Текст:** [OWASP XSS Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html) · [CSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html) · [OAuth 2.0 Simplified](https://www.oauth.com/).
- **VK ID:** [Как работает авторизация на Web](https://id.vk.ru/about/business/go/docs/ru/vkid/latest/vk-id/connection/start-integration/how-auth-works/auth-flow-web) · [Справочник методов API VK ID](https://id.vk.ru/about/business/go/docs/ru/vkid/latest/vk-id/connection/api-description) · [Создание и настройка приложения](https://id.vk.ru/about/business/go/docs/ru/vkid/latest/vk-id/connection/create-application).
- **Практика на проекте:** [VkAuthenticationComposer.cs](Igromania.Web/Cms/VkAuthenticationComposer.cs), [MemberRoleService.cs](Igromania.Web/Cms/MemberRoleService.cs), [CommentsController.cs](Igromania.Web/Controllers/CommentsController.cs).

## 7. HTML, CSS, JavaScript и доступность

- **Документация:** [MDN Learn Web Development](https://developer.mozilla.org/en-US/docs/Learn_web_development) · [MDN JavaScript](https://developer.mozilla.org/en-US/docs/Web/JavaScript) · [WCAG 2.2 Quick Reference](https://www.w3.org/WAI/WCAG22/quickref/).
- **Видео:** [Kevin Powell — CSS](https://www.youtube.com/@KevinPowell) · [Web Dev Simplified — JS/CSS](https://www.youtube.com/@WebDevSimplified).
- **Текст/практика:** [javascript.info](https://javascript.info/) · [web.dev Learn CSS](https://web.dev/learn/css) · [web.dev Learn Accessibility](https://web.dev/learn/accessibility) · [web.dev Learn Performance](https://web.dev/learn/performance).
- **Практика на проекте:** [home.css](Igromania.Web/wwwroot/css/home.css), [listing.css](Igromania.Web/wwwroot/css/listing.css), [home.js](Igromania.Web/wwwroot/js/home.js).

## 8. SEO, JSON-LD и машинные ленты

- **Документация:** [Google Search Central](https://developers.google.com/search/docs) · [Article structured data](https://developers.google.com/search/docs/appearance/structured-data/article) · [Review snippet](https://developers.google.com/search/docs/appearance/structured-data/review-snippet) · [Sitemaps overview](https://developers.google.com/search/docs/crawling-indexing/sitemaps/overview).
- **Видео:** [Google Search Central — YouTube](https://www.youtube.com/@GoogleSearchCentral).
- **Текст/спецификации:** [sitemaps.org protocol](https://www.sitemaps.org/protocol.html) · [RSS 2.0 specification](https://www.rssboard.org/rss-specification) · [Schema.org](https://schema.org/) · [JSON-LD](https://json-ld.org/).
- **Практика на проекте:** [SeoController.cs](Igromania.Web/Controllers/SeoController.cs), [JsonLdBuilder.cs](Igromania.Web/Seo/JsonLdBuilder.cs).

## 9. Кеширование и производительность

- **Документация:** [Caching in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/overview?view=aspnetcore-11.0) · [In-memory cache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/memory?view=aspnetcore-11.0) · [Output caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/output?view=aspnetcore-11.0) · [Response caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/response?view=aspnetcore-11.0).
- **Видео:** [Hybrid Cache changes everything — вебинар Umbraco](https://umbraco.com/webinars/hybrid-cache-changes-everything/).
- **Текст:** [web.dev Core Web Vitals](https://web.dev/articles/vitals) · [High Performance Browser Networking — бесплатная книга](https://hpbn.co/) · [LEARNING.md по кешу Umbraco](LEARNING.md) · [CACHING.md проекта](CACHING.md).
- **Практика на проекте:** [LiveContentClient.cs](Igromania.Web/Live/LiveContentClient.cs) — `IMemoryCache` и TTL; [HomeViewModelFactory.cs](Igromania.Web/ViewModels/Home/HomeViewModelFactory.cs) — получение контента из published cache.

## 10. Docker, nginx, Ansible и GitHub Actions

- **Docker:** [Get Started](https://docs.docker.com/get-started/) · [Docker Compose](https://docs.docker.com/compose/) · [Dockerfile best practices](https://docs.docker.com/build/building/best-practices/) · видео [Docker Full Course (freeCodeCamp, статья с записью курса)](https://www.freecodecamp.org/news/docker-full-course/).
- **nginx:** [Beginner’s Guide](https://nginx.org/en/docs/beginners_guide.html) · [Reverse proxy guide](https://docs.nginx.com/nginx/admin-guide/web-server/reverse-proxy/).
- **Ansible:** [Getting Started](https://docs.ansible.com/ansible/latest/getting_started/index.html) · [Playbook Guide](https://docs.ansible.com/ansible/latest/playbook_guide/index.html) · видео [Ansible 101 — Jeff Geerling (15 выпусков)](https://www.jeffgeerling.com/blog/2020/ansible-101-jeff-geerling-youtube-streaming-series/).
- **GitHub Actions:** [Actions docs](https://docs.github.com/en/actions) · [Quickstart](https://docs.github.com/en/actions/get-started/quickstart) · [GitHub Skills — интерактивные курсы](https://skills.github.com/) · видео [GitHub for Beginners: Getting started with GitHub Actions](https://github.blog/developer-skills/github/github-for-beginners-getting-started-with-github-actions/).
- **Практика на проекте:** [Dockerfile](Dockerfile), [docker-compose.yml](docker-compose.yml), [deploy.yml](.github/workflows/deploy.yml), [ansible/deploy.yml](ansible/deploy.yml).

## 11. Тестирование и качество

- **Документация:** [xUnit.net: Getting Started v3](https://xunit.net/docs/getting-started/v3/getting-started) · [Unit testing C# with .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test) · [Playwright for .NET](https://playwright.dev/dotnet/docs/intro).
- **Видео:** [Playwright — официальный YouTube-канал](https://www.youtube.com/@Playwrightdev).
- **Текст/практика:** [Playwright: Locators](https://playwright.dev/dotnet/docs/locators) · [k6 docs](https://grafana.com/docs/k6/latest/) — для будущих нагрузочных тестов.
- **Практика на проекте:** [scripts/smoke_test.py](scripts/smoke_test.py) — HTTP smoke и обход sitemap; [IMPLEMENTATION_STATUS.md](docs/IMPLEMENTATION_STATUS.md) — что ещё не покрыто тестами.

## 12. Git и совместная работа

- **Документация:** [Pro Git — бесплатная книга](https://git-scm.com/book/en/v2) · [GitHub Flow](https://docs.github.com/en/get-started/using-github/github-flow).
- **Видео:** [Learn Git in Detail — freeCodeCamp (статья с курсом)](https://www.freecodecamp.org/news/learn-git-in-detail-to-manage-your-code/).
- **Текст/практика:** [Learn Git Branching — интерактивный тренажёр](https://learngitbranching.js.org/).
- **Практика на проекте:** [README.md](README.md) — структура репозитория; GitHub Issues `W0–W10` и [трекер #14](https://github.com/borisgarin01/Igromania/issues/14).

## Если нужно ещё глубже

- **Архитектура веб-приложений:** [Microsoft Azure Architecture Center](https://learn.microsoft.com/en-us/azure/architecture/) · [12factor.net](https://12factor.net/).
- **Наблюдаемость:** [Logging in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/?view=aspnetcore-11.0) · [OpenTelemetry .NET](https://opentelemetry.io/docs/languages/net/).
- **Безопасность зависимостей:** [NuGet vulnerability auditing](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages) — актуально из-за предупреждения `NU1903` в проекте.
