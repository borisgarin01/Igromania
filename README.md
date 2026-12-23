# Игромания — учебный клон на Umbraco

Веб-портал о видеоиграх, кино, железе и индустрии: новости, статьи, обзоры, база игр, рубрики, теги, авторы и спецпроекты. Проект повторяет публичную структуру и сценарии [igromania.ru](https://www.igromania.ru), но использует собственные шаблоны, модель контента и API.

Стек: ASP.NET Core / .NET 11, Umbraco CMS 18.x, Razor, SQL Server 2025 Express, Docker + nginx + Ansible.

## Документация

- [Техническое задание — Markdown](docs/igromania-clone-spec.md)
- [Техническое задание — Word](docs/igromania-clone-spec.docx)
- [Статус реализации](docs/IMPLEMENTATION_STATUS.md)
- [Headless API](HEADLESS_API.md)
- [Кеширование](CACHING.md)
- [Материалы для изучения Umbraco и кеширования](LEARNING.md)
- [Подборка видео, документации и уроков по стеку проекта](LEARNING_RESOURCES.md)

План работ и стадии: [GitHub Projects #3](https://github.com/users/borisgarin01/projects/3), [трекер проекта #14](https://github.com/borisgarin01/Igromania/issues/14). Milestones `M0–M4` и поле `Stage` у потоков `W0–W10` также доступны в GitHub.

## Что уже работает

- Главная страница: hero/top stories, «Новости компаний», «Рецензии», «Статьи», «Видео», промо спецпроекта, подборки по тегам, футер, мобильная навигация.
- Материалы: `/news/{id}/{slug}/`, `/article/{id}/{slug}/`, `/review/{id}/{slug}/`; canonical/301, обработка старых `.html`-адресов, рейтинг и блоки обзора, related, теги, автор, комментарии.
- Ленты `/news/`, `/articles/`, `/reviews/`, рубрики, теги и авторы. Пагинация по 18 карточек, `?page=N`, на обзорах — `?rating=high`. Некорректный номер страницы → 400.
- Поиск: `/search/?q=…` по заголовку, описанию, автору и тегам.
- База игр: `/games/` с поиском, фильтрами `genre` и `platform`; `/game/{id}/{slug}/`.
- Спецпроект `/plots/{slug}/` и информационные страницы (`/ad/`, `/privacy/`, `/agreement/`, `/recommendations/`, технические требования).
- Headless API `/api/headless/v1` и [его документация](HEADLESS_API.md); для внешних программ — OpenAPI `/api/headless/v1/openapi.json` и CORS на чтение; административные write-API для news/reviews и общего контента.
- Админка news/reviews: формы создания, редактирования и публикации; Member-роли Editors/Admins; antiforgery; вход по email и VK ID; комментарии.
- Live fallback: отсутствующие локально материалы и игры подтягиваются из публичного JSON API igromania.ru и кешируются.
- SEO: title/description/canonical/Open Graph, JSON-LD (`NewsArticle`, `Article`, `Review`), динамические `/sitemap.xml` и `/sitemap-*.xml`, `/robots.txt`, `/rss/yandex.rss`.
- Smoke-проверка API, HTML-страниц и рекурсивного обхода sitemap: [scripts/smoke_test.py](scripts/smoke_test.py).

Подробная карта соответствия требованиям и незакрытые пункты — в [IMPLEMENTATION_STATUS.md](docs/IMPLEMENTATION_STATUS.md).

## Локальный запуск

1. Нужны .NET SDK 11 и доступный SQL Server. Для локального IIS-профиля сайт обычно открывается по `https://igromania.local`.
2. Создайте локальный конфиг с секретами из шаблона:

   ```powershell
   Copy-Item Igromania.Web/appsettings.Development.example.json Igromania.Web/appsettings.Development.json
   ```

   Заполните строку подключения `ConnectionStrings:umbracoDbDSN`, `VkId:ClientSecret` и `Umbraco:CMS:Imaging:HMACSecretKey`. Файл `appsettings.Development.json` в `.gitignore`; значения в репозиторий не коммитятся.
3. Запустите проект из Visual Studio через профиль `IIS` (см. `Properties/launchSettings.json`) или:

   ```powershell
   dotnet run --project Igromania.Web
   ```

   При необходимости задайте `ASPNETCORE_URLS` и `ASPNETCORE_ENVIRONMENT=Development`.
4. Проверьте:

   ```powershell
   dotnet build Igromania.Web -c Debug
   python scripts/smoke_test.py --base-url https://igromania.local --insecure --crawl
   ```

   Smoke-проверка использует только стандартную библиотеку Python. Флаг `--insecure` нужен для локального самоподписанного сертификата.

### Docker Compose

```powershell
Copy-Item .env.example .env
# заполните .env: MSSQL_SA_PASSWORD, VK_CLIENT_ID, VK_CLIENT_SECRET, UMBRACO_HMAC_SECRET_KEY
docker compose up -d --build
```

`docker-compose.yml` больше не содержит паролей/секретов по умолчанию: без значений в `.env` запуск намеренно останавливается с сообщением о недостающей переменной.

## Конфигурация и секреты

Не коммитьте в репозиторий:

- строку подключения к БД с паролем;
- `VkId:ClientSecret`;
- `Umbraco:CMS:Imaging:HMACSecretKey`;
- значения Ansible-переменных `db_password`, `vk_client_secret`, `umbraco_hmac_secret_key`.

Ansible берёт значения из окружения: `IGROMANIA_DB_PASSWORD`, `IGROMANIA_VK_CLIENT_SECRET`, `IGROMANIA_UMBRACO_HMAC_SECRET_KEY`, `IGROMANIA_UMBRACO_ADMIN_PASSWORD`. В GitHub Actions они должны быть добавлены в Environment secrets окружения `production` под теми же именами (вместе с `SSH_PRIVATE_KEY` и `SSH_KNOWN_HOSTS`). `IGROMANIA_UMBRACO_ADMIN_PASSWORD` — пароль администратора для Unattended Install при первом запуске на пустой БД.

Текущий production-адрес: [rankings-meta.ru](https://rankings-meta.ru). После восстановления рабочей БД для администратора из неё используется новый пароль из локального игнорируемого файла `.tmp/umbraco-admin-password.txt`; логин — email администратора.

Публичные домены главной страницы задаются в `Site:Domains` (по умолчанию `rankings-meta.ru`). Локально `appsettings.Development.json` переопределяет их на `igromania.local`; в Docker Compose и Ansible значение приходит из `DOMAIN` (`Site__Domains__0`). При старте приложение само привязывает эти домены к главной, если их ещё нет в БД.

> **Важно:** ранее эти значения уже попадали в историю git. Их нужно перевыпустить у правообладателей: сменить пароль SQL-пользователя, перевыпустить client secret приложения VK ID и сгенерировать новый HMAC-ключ изображений. Простое удаление из текущих файлов не отзывает скомпрометированные значения; старые коммиты истории автоматически не переписываются.

## Структура

| Путь | Назначение |
| --- | --- |
| `Igromania.Web/Controllers/` | публичные маршруты, поиск, SEO, ленты, админка, аккаунт, комментарии |
| `Igromania.Web/Controllers/Api/` | Headless API, admin API, comments/account API |
| `Igromania.Web/Headless/` | DTO, пагинация, сервис публичного API |
| `Igromania.Web/Seo/` | JSON-LD builder для материалов |
| `Igromania.Web/Live/` | клиент JSON API igromania.ru, рендер блоков, fallback |
| `Igromania.Web/Cms/` | content types, writers, seed, роли, VK authentication |
| `Igromania.Web/ViewModels/`, `Views/` | view-модели и Razor-шаблоны |
| `Igromania.Web/App_Data/` | сид-данные: материалы, игры, инфостраницы, спецпроекты, главная |
| `Igromania.Web/wwwroot/css/listing.css` | стили лент, фильтров, поиска и пагинации |
| `scripts/smoke_test.py` | HTTP-smoke и проверка всех URL из sitemap |
| `docs/` | ТЗ, статус реализации, DOCX-версия ТЗ |

Соглашения по коду: каждый C#-тип (`class`, `record`, `struct`, `interface`, `enum`) живёт в отдельном файле с тем же именем; вложенные helper-типы выносятся в самостоятельные `internal`-типы. Публичные контракты API и маршруты меняются вместе с документацией в `HEADLESS_API.md` и `docs/igromania-clone-spec.md`.

## Полезные маршруты

| Маршрут | Что отдаёт |
| --- | --- |
| `/api/headless/v1` | discovery и ссылки на ресурсы |
| `/api/headless/v1/openapi.json` | OpenAPI 3.0.3 со схемами публичного API |
| `/api/headless/v1/news?page=1&pageSize=5` | пагинированный список |
| `/api/headless/v1/news/{materialId}` | деталь материала с `bodyHtml` |
| `/api/headless/v1/games` | каталог игр (фильтры `q`, `genre`, `platform`) |
| `/sitemap.xml` | индекс sitemap по типам |
| `/robots.txt` | правила обхода и ссылка на sitemap |
| `/rss/yandex.rss` | RSS последних 50 материалов |
| `/search/?q=GTA` | HTML-поиск |
| `/reviews/?rating=high` | обзоры с оценкой ≥ 8 |
| `/games/?genre=RPG` | фильтр каталога игр |
