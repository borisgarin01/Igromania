# Статус реализации копии igromania.ru

**Дата среза:** 23.12.2026  
**Основание:** [техническое задание](igromania-clone-spec.md) и [GitHub Projects #3](https://github.com/users/borisgarin01/projects/3).  
**Статусы:** Done — в объёме текущего инкремента реализовано и проверено; Partial — есть рабочая основа, часть требований остаётся; Open — не начиналось.

## Сводка по потокам

| Поток | Статус | Комментарий |
| --- | --- | --- |
| W0 — Архитектор/интегратор | Done | ТЗ, контракты DTO/маршрутов, GitHub Milestones и Project; общие файлы ведутся через интеграционный поток |
| W1 — Контентная модель и запись | Done | Content types, writers, seed; в API сейчас 66 новостей, 30 статей, 21 обзор |
| W2 — Оболочка и дизайн-система | Done | Layout, главная, шапка/футер, мобильная навигация, стили лент |
| W3 — Страницы материалов | Done | News/article/review, canonical/301, review-блоки, related, JSON-LD, live fallback |
| W4 — Игры | Done | `/games/` с `q`, `genre`, `platform`; карточка `/game/{id}/{slug}/`, 113 игр в каталоге |
| W5 — Ленты и таксономия | Done | Пагинация по 18, `?page=N`, `?rating=high`, рубрики, теги, авторы, поиск `/search/` |
| W6 — Админка, роли, auth | Partial | CRUD и формы news/reviews, write-API, роли, antiforgery, вход/VK, комментарии. UI для article/game/plot/info/home и избранное — нет |
| W7 — Headless API v1 | Done | Списки, детали, фильтры, сортировки, пагинация, коды 400/404, `HEADLESS_API.md`, OpenAPI `/api/headless/v1/openapi.json`, CORS для внешних клиентов |
| W8 — Импорт и live fallback | Done | Ленивая загрузка материалов/игр из `/api/v3/*`, кеш 30/5 минут, HTML-санитизация, рекурсивные ссылки |
| W9 — SEO, инфраструктура, наблюдаемость | Partial | Sitemap/robots/RSS/JSON-LD и конфигурация секретов готовы; метрик/health-check/автоматического CI-тестирования пока нет |
| W10 — QA и автоматизация | Partial | Добавлен HTTP smoke + обход sitemap (455 URL, 0 ошибок); xUnit/Playwright-набор ещё не заведён |

## Сделано в инкременте 23.12.2026

### W4/W5: ленты, фильтры, поиск

- HTML-ленты отдают по 18 карточек: `/news/`, `/articles/`, `/reviews/`, рубрики, теги, авторы.
- Пагинация `?page=N`; нечисловой/нулевой `page` → 400 с JSON `message`.
- Сортировка по реальной дате материала (`GetSortDate`), а не только по дате изменения документа.
- `/reviews/?rating=high` — фильтр оценок ≥ 8 с переключателем «Все / Высокие оценки».
- `/games/?q=&genre=&platform=` — поиск и фильтры каталога, списки жанров/платформ строятся из каталога; фильтр сохраняется в ссылках пагинации.
- `/search/?q=` — поиск по заголовку, описанию, автору, тегам с пагинацией; пустой запрос даёт форму без ошибки.
- Ссылки пагинации и фильтров учитывают текущие query-параметры; canonical страницы 2+ содержит `?page=N`.
- CSS лент, поиска, фильтров и пагинации в `wwwroot/css/listing.css`.

### W9: SEO и машинные ленты

- `/sitemap.xml` — индекс из 8 дочерних sitemap: `pages`, `news`, `articles`, `reviews`, `games`, `tags`, `rubrics`, `plots`.
- В sitemap попадают только материалы с каноническим `materialId` и `slug`; три тестовых материала без канонического пути (1 news + 2 articles) пропускаются. Остальные 65 news, 28 articles, 21 review, 113 игр, 202 тега, 14 рубрик, 1 сюжет и 11 статических/инфо-URL включены.
- `/robots.txt` — динамический, закрывает `/api/`, `/admin/`, `/account/`, `/search/`, указывает sitemap с текущим хостом.
- `/rss/yandex.rss` — RSS 2.0 на 50 последних материалов.
- JSON-LD `NewsArticle`, `Article`, `Review`: headline, description, url, image, datePublished, author (Person), publisher, articleSection; у Review — `itemReviewed` (`VideoGame`), `reviewRating`, `reviewBody`.
- Кодирование JSON-LD безопасно для вставки в `<script>` (`JavaScriptEncoder.Default` экранирует `<`, `>`, `&`).

### W7: API для сторонних программ

- Discovery `GET /api/headless/v1` теперь сообщает ссылку `openApi` и параметры `cors`.
- Добавлена машиночитаемая OpenAPI 3.0.3 спецификация: `GET /api/headless/v1/openapi.json` (18 путей, 13 схем, исходник `Igromania.Web/App_Data/headless-openapi.json`).
- Включён CORS только для `/api/headless/v1/*`: любой origin, методы `GET`/`OPTIONS`, раскрывается `X-Total-Count`; остальные маршруты без CORS.
- API остаётся публичным read-only без ключей; rate limit не настроен.

### W10: проверка

- Добавлен `scripts/smoke_test.py` (только стандартная библиотека Python): проверяет главную, ленты, пагинацию, фильтры, поиск, Headless API, sitemap, robots, RSS.
- С `--crawl` скрипт читает `sitemap.xml`, все 8 дочерних sitemap и проверяет каждый URL; на дату среза — 47 проверок, 455 уникальных URL, 0 ошибок.
- Локальная сборка: `dotnet build Igromania.Web -c Debug -o .tmp/build-check --no-restore` — 0 ошибок; остаётся одно известное NuGet-предупреждение `NU1903` для `Microsoft.Bcl.Cryptography 10.0.2`.
- Сайт проверен по HTTP на локальном IIS (`https://igromania.local`).

### Безопасность и документация

- VK ClientSecret, пароль SQL и HMAC-ключ изображений убраны из отслеживаемых `appsettings.json`, `docker-compose.yml`, `.env.example` и Ansible vars.
- Для локального запуска добавлен шаблон `appsettings.Development.example.json`; реальный файл `appsettings.Development.json` внесён в `.gitignore`.
- Docker Compose требует значения из `.env`; Ansible получает `IGROMANIA_DB_PASSWORD`, `IGROMANIA_VK_CLIENT_SECRET`, `IGROMANIA_UMBRACO_HMAC_SECRET_KEY`, `IGROMANIA_UMBRACO_ADMIN_PASSWORD` из окружения, GitHub Actions передаёт их из secrets среды `production`.
- Деплой выполнен на [rankings-meta.ru](https://rankings-meta.ru): workflow зелёный, production smoke — 47 проверок / 455 URL, 0 ошибок. Для чистой БД настроен Unattended Install; при старте код сам создаёт отсутствующие базовые content types/шаблоны (`homePageModel`, `new`, `review`, `article`) и импортирует контент из `App_Data`, поэтому рабочая БД перенесена из локальной копии только ради уже накопленных данных. Для главной страницы на новом хосте нужно назначить домен.
- Добавлен [README](../README.md).
- Добавлена подборка [видео, документации и текстовых уроков](../LEARNING_RESOURCES.md) по технологиям проекта; ссылки проверены на HTTP 200.
- Код разложен по правилу «один C#-тип — один файл»: 193 типа в 193 файлах с совпадающими именами; вложенные helper-типы (`SchemaContext`, `CommentRow`, `SitemapEntry`, `ContentKind`, Home*-aliases) вынесены в отдельные файлы.
- ⚠️ Секреты уже существовали в предыдущих коммитах. Их следует перевыпустить: сменить пароль SQL, VK client secret и HMAC-ключ. Удаление из текущих файлов не отзывает старые значения; переписывание истории не выполнялось.

## Что остаётся

1. **W6:** UI-админка для статей, игр, спецпроектов, инфостраниц и блоков главной (сейчас частично через API/JSON); избранное (FR-USER-04); предпросмотр черновиков и аудит.
2. **W9/W10:** health-check и метрики, rate limit для логина/комментариев/поиска, серверный output cache с инвалидацией, CI-джобы под build/smoke/контрактные тесты.
3. **W10:** xUnit-тесты мапперов/JSON-LD/sanitizer/пагинации и Playwright E2E; текущий smoke проверяет HTTP-поведение, но не заменяет unit-тесты.
4. **Архив:** в локальном сиде нет всего архива igromania.ru; отсутствующие материалы и игры доступны через live fallback, а не через полную офлайн-выгрузку.
5. **Не входит в объём копии:** реальные рекламные интеграции, внешние плееры, полноценная модерация комментариев и продуктовые механики, не описанные в ТЗ.

## Проверка по GitHub

- Milestones: [M0](https://github.com/borisgarin01/Igromania/milestone/1), [M1](https://github.com/borisgarin01/Igromania/milestone/2), [M2](https://github.com/borisgarin01/Igromania/milestone/3), [M3](https://github.com/borisgarin01/Igromania/milestone/4), [M4](https://github.com/borisgarin01/Igromania/milestone/5).
- Проект: [Igromania · Projects #3](https://github.com/users/borisgarin01/projects/3), поле `Stage` у потоков W0–W10.
- Общий план и чек-лист: [issue #14](https://github.com/borisgarin01/Igromania/issues/14).
- Потоки W0–W10: [issues #3–#13](https://github.com/borisgarin01/Igromania/issues?q=is%3Aissue).
