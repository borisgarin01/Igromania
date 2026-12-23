# Headless API

Публичный read-only API для получения структурированного JSON-контента сайта.

- Базовый URL: `/api/headless/v1`
- Формат: `application/json; charset=utf-8`, поля в `camelCase`
- Аутентификация не требуется
- Discovery: `GET /api/headless/v1`
- Машиночитаемая спецификация: `GET /api/headless/v1/openapi.json` (OpenAPI 3.0.3)
- CORS: чтение с любого origin (`GET`, `OPTIONS`), раскрывается заголовок `X-Total-Count`

## Для сторонних программ

API можно использовать из внешних сервисов, CLI-утилит, ботов и браузерных приложений:

- ключ или регистрация не нужны — API публичный и read-only;
- discovery-ответ `GET /api/headless/v1` содержит ссылку `openApi` и параметры `cors`;
- OpenAPI-спецификация лежит в `Igromania.Web/App_Data/headless-openapi.json`
  и отдаётся по `/api/headless/v1/openapi.json` — её можно загрузить в Swagger UI,
  Postman, Insomnia или генератор клиентов;
- в OpenAPI описаны 18 маршрутов: материалы, игры, страницы, спецпроекты и discovery;
- браузерный пример:

  ```javascript
  const response = await fetch(
    "https://igromania.local/api/headless/v1/news?page=1&pageSize=5&sort=date_desc"
  );
  const page = await response.json();
  console.log(page.items);
  ```

Ответы дополнительно содержат `X-Total-Count`. CORS применяется только к путям
`/api/headless/v1/*`; административные и служебные маршруты остаются без CORS.
Rate limit и API-ключи пока не настроены: API следует вызывать умеренно и
кешировать данные на стороне клиента.

## Контент

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/api/headless/v1/{articles\|news\|reviews}` | Постраничный список материалов |
| `GET` | `/api/headless/v1/{articles\|news\|reviews}/{materialId}` | Полный материал по `materialId` (или внутреннему id) |
| `GET` | `/api/headless/v1/{articles\|news\|reviews}/slug/{slug}` | Полный материал по slug |

Параметры списка:

- `page` — страница, начиная с `1` (по умолчанию `1`)
- `pageSize` — размер страницы, `1..100` (по умолчанию `20`)
- `q` — поиск по заголовку, описанию, автору и тегам
- `category` — название категории или её URL-slug (`igrovyie-novosti`, `/industriya/` и т.п.)
- `tag` — название тега (без `#`)
- `authorId` — числовой id автора из `authorUrl`
- `sort` — `date_desc` (по умолчанию), `date_asc`, `title_asc`, `title_desc`

Ответ списка:

```json
{
  "items": [
    {
      "id": 1234,
      "key": "00000000-0000-0000-0000-000000000000",
      "contentType": "news",
      "materialId": "170850",
      "slug": "mobilnyij-shuter-destiny-rising-zakroyut-21-fevralya",
      "title": "Мобильный шутер Destiny: Rising закроют 21 февраля",
      "description": "...",
      "url": "/news/170850/mobilnyij-shuter-destiny-rising-zakroyut-21-fevralya/",
      "coverImageUrl": "https://...",
      "coverImageAlt": "...",
      "coverCaption": "...",
      "category": "Игровые новости",
      "categoryUrl": "/igrovyie-novosti/",
      "date": "21 декабря 2026",
      "author": "Николай Семак",
      "authorUrl": "/authors/1080/",
      "authorId": 1080,
      "tags": ["Destiny: Rising", "игры"],
      "updatedAt": "2026-12-22T00:00:00Z"
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalItems": 66,
  "totalPages": 4,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

Заголовок `X-Total-Count` дублирует общее количество найденных элементов.

Детальная карточка (`.../{materialId}` и `.../slug/{slug}`) содержит все поля списка, а также:

- `bodyHtml` — HTML тела материала
- `related` — массив `{ "title", "url" }`
- `relatedAllUrl`
- для обзоров: `rating`, `ratingColor`, `userRating`, `userRatingColor`, `gameTitle`, `gameCoverUrl`,
  `gameCoverAlt`, `verdict`, `pros`, `cons`, `howWePlayed`, `localization`

## Игры

| Метод | Путь |
| --- | --- |
| `GET` | `/api/headless/v1/games` |
| `GET` | `/api/headless/v1/games/{id}` |
| `GET` | `/api/headless/v1/games/slug/{slug}` |

Параметры списка: `page`, `pageSize`, `q`, `genre`, `platform`,
`sort=name_asc|name_desc|rating_desc|rating_asc`.

Поля: `id`, `slug`, `name`, `description`, `url`, `imageUrl`, `releaseDate`,
`releaseYear`, `rating`, `genres`, `platforms`, `developers`, `publishers`.
Детальная карточка дополнительно содержит `reviews` (id, title, slug, url, rating).

## Страницы и спецпроекты

| Метод | Путь | Описание |
| --- | --- | --- |
| `GET` | `/api/headless/v1/pages` | Список информационных страниц |
| `GET` | `/api/headless/v1/pages/{path}` | HTML страницы (`privacy`, `agreement`, `ad`, `recommendations`, `technical-requirements/igromania`, `technical-requirements/igromania/en`) |
| `GET` | `/api/headless/v1/plots` | Список спецпроектов |
| `GET` | `/api/headless/v1/plots/{slug}` | Спецпроект с материалами |

## Ответы об ошибках

- `400` — неверные `page`, `pageSize` или `sort`: `{ "message": "..." }`
- `404` — неизвестный тип контента, id, slug или путь

## Примеры

```bash
curl "https://igromania.local/api/headless/v1"
curl "https://igromania.local/api/headless/v1/news?page=1&pageSize=5&sort=date_desc"
curl "https://igromania.local/api/headless/v1/news/170850"
curl "https://igromania.local/api/headless/v1/reviews/slug/obzor-chained-beasts-svyazanyi-odnoj-tselyu"
curl "https://igromania.local/api/headless/v1/games?genre=Экшен&platform=PC"
curl "https://igromania.local/api/headless/v1/pages/privacy"
```

Старые эндпоинты `/api/content/...` и `/api/home` оставлены для обратной совместимости.

## Кеширование

- HTTP-ответы `/api/headless/v1/*` не кешируются на уровне HTTP: output cache, `ETag` и `Cache-Control` для них не настроены.
- Списки и детали читают опубликованный контент через `IPublishedContentQuery`, то есть используется штатный published cache Umbraco.
- Список материалов по типу кешируется в `AppCaches.RuntimeCache` (Umbraco): `HeadlessContentService.All(alias)` — ключ `headless-content-{alias}`, 1 минута; сбрасывается по уведомлениям публикации, снятия с публикации, удаления и перемещения контента, а также по `ContentCacheRefresherNotification`.
- `GET`-ответы с телом материала собираются из актуального published cache; после публикации в Umbraco контент обновится без отдельного сброса.
- Fallback-материалы и игры с igromania.ru кешируются в `AppCaches.RuntimeCache` (Umbraco) на 30 минут (отрицательный ответ `404` — на 5 минут); кеш локален для процесса.
- Каталоги игр и страниц (`games.json`, `info-pages.json`, `plots.json`) загружаются один раз при первом обращении (singleton-сервисы).

Подробная карта кешей, что не включено и как инвалидировать кеш при публикации: [CACHING.md](./CACHING.md).
