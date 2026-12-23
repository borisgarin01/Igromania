# Кеширование

Документ описывает, какие кеши используются в проекте, что кешируется вручную и что нужно помнить при инвалидации.

## Слои Umbraco

| Слой | Назначение | Инвалидация |
| --- | --- | --- |
| Published Content Cache (`IPublishedContentQuery` / `IPublishedContent`) | Отдаёт опубликованный контент без запроса к БД на каждый рендер | Автоматически при публикации, снятии с публикации, перемещении и удалении контента |
| `AppCaches.RuntimeCache` (`IAppPolicyCache`) | Собственный кеш приложения в памяти процесса (списки Headless-контента, live-fallback) | По TTL и по уведомлениям Umbraco (см. ниже) |
| `AppCaches.RequestCache`, `IsolatedCaches` | В проекте не используются | — |
| Website Output Caching | Кеширует готовый HTML Razor-страниц на сервере | По TTL или автоматически по тегам контента (ключ, предки, тип, связи) |
| Delivery API Output Caching | Кеширует ответы встроенного Umbraco Delivery API | По TTL или по тегам контента |
| HTTP-кеш (`Cache-Control`, `ETag`, `[ResponseCache]`) | Кеш в браузере и на CDN/прокси | Заголовками ответа |

`[ResponseCache]` сейчас стоит только на SEO-эндпоинтах в `Controllers/SeoController.cs`: `/robots.txt` (1 час), `/sitemap.xml`, `/sitemap-{section}.xml`, `/rss/yandex.rss` (по 5 минут).

Подробности:

- [Caching — обзор](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/caching)
- [Website Output Caching](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/caching/website-output-caching)
- [Output Caching для Content Delivery API](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/headless-and-apis/content-delivery-api/output-caching)
- [Cache & Distributed Cache](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache)
- [Accessing the Cache (AppCaches)](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/application-cache)
- [Cache Seeding](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/cache-seeding)

`IPublishedContentQuery` — это не «сырой» результат БД: страницы, фабрики view-моделей и Headless API читают его из published cache Umbraco.
Кеш ленивый: узел попадает в память при первом обращении. Для прогрева нужных узлов при старте используется `ISeedKeyProvider` (Cache Seeding).

## Собственный кеш на `AppCaches.RuntimeCache`

Для данных, которые Umbraco сам не кеширует, проект использует **`AppCaches.RuntimeCache`** — штатный runtime-кеш Umbraco (`IAppPolicyCache` поверх `MemoryCache`), а не отдельный `IMemoryCache`:

- `Live/LiveContentClient.cs` — fallback в JSON API igromania.ru. В `Program.cs` больше нет `AddMemoryCache()`: `LiveContentClient` получает `AppCaches` и держит ссылку на `RuntimeCache`.
- `Headless/HeadlessContentService.cs` — список опубликованных материалов по alias для `/api/headless/v1/*`. `All(alias)` отдаёт `IReadOnlyList<IPublishedContent>` из `headless-content-{alias}`; при первом обращении после сброса список собирается из `IPublishedContentQuery.ContentAtRoot()`.

`GetCacheItem<T>(key, factory, timeout)` возвращает значение из фабрики, если ключа нет, и кладёт его в кеш на `timeout`. Лямбда-фабрика не выполняется при попадании в кеш. Важно: если фабрика вернула `null`, `RuntimeCache` не запоминает это значение и в следующий раз снова вызовет фабрику. Поэтому отрицательный ответ live-API (`404`) хранится не как `null`, а как служебный объект-маркер `NotFoundMarker`, а `GetAsync` проверяет его через `ReferenceEquals`.

### Ключи и время жизни

| Что | Где | Ключ | TTL | Сброс |
| --- | --- | --- | --- | --- |
| Материал, отсутствующий локально (fallback с igromania.ru) | `LiveContentClient.GetMaterialAsync` | `live-material-{kind}-{id}` | 30 мин; ответ `404` — 5 мин | Только TTL (данные внешние) |
| Игра, отсутствующая в локальном каталоге | `LiveContentClient.GetGameAsync` | `live-game-{id}` | 30 мин; ответ `404` — 5 мин | Только TTL (данные внешние) |
| Список материалов для Headless API (`news`, `reviews`, `articles`) | `HeadlessContentService.All` | `headless-content-{alias}` | 1 мин | Уведомления Umbraco + TTL как страховка |
| Каталог игр | `GameCatalog` | — (singleton) | До перезапуска приложения | Перезапуск |
| Информационные страницы и спецпроект | `InfoPageCatalog` | — (singleton) | До перезапуска приложения | Перезапуск |
| Снапшоты главной (`home-data.json`, `next-data.json`) | `HomeViewModelFactory.CreateFromSnapshot` | Не кешируются — файлы читаются при каждом вызове | — | — |

Ответы `/api/headless/v1/*` на уровне HTTP не кешируются (нет output cache, `ETag` и `Cache-Control`), но данные списков берутся из `headless-content-{alias}`.

## Инвалидация кеша Headless-списков

`Cms/HeadlessContentCacheComposer.cs` регистрирует `Cms/HeadlessContentCacheInvalidator.cs` на уведомлениях Umbraco:

- `ContentPublishedNotification`
- `ContentUnpublishedNotification`
- `ContentDeletedNotification`
- `ContentMovedNotification`
- `ContentCacheRefresherNotification` — обновление published cache, пришедшее через cache refresher (в том числе на других инстансах в load-balanced окружении)

Обработчик вызывает `AppCaches.RuntimeCache.ClearByKey("headless-content-")` — удаляются все списки по всем alias, следующий запрос наполняет кеш заново. TTL в 1 минуту оставлен как страховка на случай пропущенного уведомления.

`RuntimeCache` живёт в памяти одного процесса. В текущем деплое веб-инстанс один, поэтому уведомления локального инстанса закрывают все изменения. При появлении нескольких веб-инстансов `ContentCacheRefresherNotification` приходит на каждый из них при обработке инструкций refresher'а; для данных, не связанных с контентом Umbraco, понадобится собственный `ICacheRefresher` или распределённый кеш. Live-fallback от Umbraco-контента не зависит и сбрасывается только по TTL.

`GameCatalog` и `InfoPageCatalog` — singleton-сервисы, которые читают JSON один раз при первом создании. Чтобы обновить эти данные, нужно изменить файлы в `App_Data` и перезапустить приложение (либо переписать сервисы на `IOptionsMonitor`/сброс по изменению файла).

## Что сейчас не включено

В `appsettings.json` нет секций `Umbraco:CMS:Website:OutputCache` и `Umbraco:CMS:DeliveryApi:OutputCache` — значит, оба output-кеша выключены (по умолчанию они opt-in). HTTP-заголовки `Cache-Control` и `ETag` для `/api/headless/v1` также не выставляются. Nginx в `nginx/templates/default.conf.template` просто проксирует запросы в приложение и ничего не кеширует. `HeadlessContentService` — scoped-сервис: сам по себе он состояние не хранит, кеш живёт в singleton `AppCaches`.

Если включать output caching:

- Для сайта — `Umbraco:CMS:Website:OutputCache:Enabled`. Страницы с формами/антифоргери-токенами, авторизованные запросы и `Cache-Control: no-store` по умолчанию не кешируются, так что админка и формы не должны попасть в кеш.
- Для **встроенного** Delivery API — `Umbraco:CMS:DeliveryApi:OutputCache`. На собственный `/api/headless/v1` эта настройка не действует: у него отдельный конвейер, ему нужен собственный ASP.NET Core output cache policy.
- Для списков Headless API нужно включать vary-by по query-параметрам (`page`, `pageSize`, `q`, `category`, `tag`, `authorId`, `sort`, `genre`, `platform`), а также сбрасывать кеш при `ContentPublishedNotification` / изменении `App_Data`-справочников.

## Инвалидация собственного кеша в общем случае

Для кеша, зависящего от контента, TTL недостаточно: при публикации старые данные будут отдаваться до истечения срока. Подходы:

1. Подписаться на уведомления Umbraco (`ContentPublishedNotification`, `ContentDeletedNotification`, `ContentMovedNotification`) и удалить связанные записи — так сделано для `headless-content-*`.
2. Для контент-зависимых данных использовать `AppCaches.RuntimeCache` и удалять ключи (точечно `Clear(key)` или префиксом `ClearByKey(prefix)`) в обработчике уведомления.
3. В load-balanced окружении публиковать инвалидацию через `DistributedCache`/`ICacheRefresher` или полагаться на `ContentCacheRefresherNotification`, иначе другие инстансы не узнают об изменении.
4. Для output cache использовать теги и `EvictByTagAsync` / `EvictContentAsync` у соответствующего cache manager.

Пример с тегами и сбросом по публикации: [Working with Caching](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/examples/tags).

## Материалы для изучения

Подборка уроков, документации и видео с рекомендуемым порядком изучения вынесена в отдельный файл: [LEARNING.md](./LEARNING.md).
