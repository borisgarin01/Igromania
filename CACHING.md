# Кеширование

Документ описывает, какие кеши используются в проекте, что кешируется вручную и что нужно помнить при инвалидации.

## Слои Umbraco

| Слой | Назначение | Инвалидация |
| --- | --- | --- |
| Published Content Cache (`IPublishedContentQuery` / `IPublishedContent`) | Отдаёт опубликованный контент без запроса к БД на каждый рендер | Автоматически при публикации, снятии с публикации, перемещении и удалении контента |
| `AppCaches.RuntimeCache`, `RequestCache`, `IsolatedCaches` | Кеш для данных приложения, которые Umbraco не кеширует сам | Вручную по TTL или через `ICacheRefresher` / уведомления |
| Website Output Caching | Кеширует готовый HTML Razor-страниц на сервере | По TTL или автоматически по тегам контента (ключ, предки, тип, связи) |
| Delivery API Output Caching | Кеширует ответы встроенного Umbraco Delivery API | По TTL или по тегам контента |
| HTTP-кеш (`Cache-Control`, `ETag`) | Кеш в браузере и на CDN/прокси | Заголовками ответа |

Подробности:

- [Caching — обзор](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/caching)
- [Website Output Caching](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/caching/website-output-caching)
- [Output Caching для Content Delivery API](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/headless-and-apis/content-delivery-api/output-caching)
- [Cache & Distributed Cache](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache)
- [Accessing the Cache (AppCaches)](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/application-cache)
- [Cache Seeding](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/cache-seeding)

`IPublishedContentQuery` — это не «сырой» результат БД: страницы, фабрики view-моделей и Headless API читают его из published cache Umbraco.
Кеш ленивый: узел попадает в память при первом обращении. Для прогрева нужных узлов при старте используется `ISeedKeyProvider` (Cache Seeding).

## Что кешируется в проекте вручную

| Что | Где | Хранилище | Время жизни | Область |
| --- | --- | --- | --- | --- |
| Материал, отсутствующий локально (fallback с igromania.ru) | `LiveContentClient.GetMaterialAsync` | `IMemoryCache` | 30 минут; ответ `404` — 5 минут | Память процесса |
| Игра, отсутствующая в локальном каталоге | `LiveContentClient.GetGameAsync` | `IMemoryCache` | 30 минут; ответ `404` — 5 минут | Память процесса |
| Каталог игр | `GameCatalog` | `List<GameEntry>` в singleton, загружается из `App_Data/games.json` | До перезапуска приложения | Память процесса |
| Информационные страницы и спецпроект | `InfoPageCatalog` | Словари в singleton из `App_Data/info-pages.json`, `App_Data/plots.json` | До перезапуска приложения | Память процесса |
| Ответы `/api/headless/v1/*` | контроллеры `Headless*ApiController` | Не кешируются | — | — |

Ключи `LiveContentClient`: `live-material-{kind}-{id}` и `live-game-{id}`. Ответы с ошибкой (кроме `404`) не кешируются; при сетевой ошибке или `5xx` сервис возвращает `null`, и страница отвечает `404`/недоступна до следующего запроса. `IMemoryCache` живёт только в одном процессе: после рестарта кеш пуст, а при нескольких инстансах у каждого свой.

`GameCatalog` и `InfoPageCatalog` — singleton-сервисы, которые читают JSON один раз при первом создании. Чтобы обновить эти данные, нужно изменить файлы в `App_Data` и перезапустить приложение (либо переписать сервисы на `IOptionsMonitor`/сброс по изменению файла).

`HeadlessContentService` — scoped и без собственного кеша: каждый запрос `/api/headless/v1` заново обходит published-контент Umbraco. Снапшоты главной (`HomeViewModelFactory.CreateFromSnapshot`) читают `home-data.json` и `next-data.json` с диска при каждом вызове.

## Что сейчас не включено

В `appsettings.json` нет секций `Umbraco:CMS:Website:OutputCache` и `Umbraco:CMS:DeliveryApi:OutputCache` — значит, оба output-кеша выключены (по умолчанию они opt-in). HTTP-заголовки `Cache-Control` и `ETag` для `/api/headless/v1` также не выставляются. Nginx в `nginx/templates/default.conf.template` просто проксирует запросы в приложение и ничего не кеширует.

Если включать output caching:

- Для сайта — `Umbraco:CMS:Website:OutputCache:Enabled`. Страницы с формами/антифоргери-токенами, авторизованные запросы и `Cache-Control: no-store` по умолчанию не кешируются, так что админка и формы не должны попасть в кеш.
- Для **встроенного** Delivery API — `Umbraco:CMS:DeliveryApi:OutputCache`. На собственный `/api/headless/v1` эта настройка не действует: у него отдельный конвейер, ему нужен собственный ASP.NET Core output cache policy.
- Для списков Headless API нужно включать vary-by по query-параметрам (`page`, `pageSize`, `q`, `category`, `tag`, `authorId`, `sort`, `genre`, `platform`), а также сбрасывать кеш при `ContentPublishedNotification` / изменении `App_Data`-справочников.

## Инвалидация собственного кеша

Для кеша, зависящего от контента, TTL недостаточно: при публикации старые данные будут отдаваться до истечения срока. Подходы:

1. Подписаться на уведомления Umbraco (`ContentPublishedNotification`, `ContentDeletedNotification`, `ContentMovedNotification`) и удалить связанные записи.
2. Для контент-зависимых данных использовать `AppCaches.RuntimeCache` и удалять ключи в обработчике уведомления.
3. В load-balanced окружении публиковать инвалидацию через `DistributedCache`/`ICacheRefresher`, иначе другие инстансы не узнают об изменении.
4. Для output cache использовать теги и `EvictByTagAsync` / `EvictContentAsync` у соответствующего cache manager.

Пример с тегами и сбросом по публикации: [Working with Caching](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/examples/tags).

## Дополнительные материалы

- [Caching primer — Umbraco Community](https://community.umbraco.com/docs/primers/caching/)
- [Cache Settings](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/configuration/cache-settings)
- [Hybrid Cache changes everything — вебинар Umbraco](https://umbraco.com/webinars/hybrid-cache-changes-everything/)
- [Caching in ASP.NET Core](https://learn.microsoft.com/aspnet/core/performance/caching/overview)
- [Output Caching middleware в ASP.NET Core](https://learn.microsoft.com/aspnet/core/performance/caching/output)
- [HybridCache в ASP.NET Core](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid)
