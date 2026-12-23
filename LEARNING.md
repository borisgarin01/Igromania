# Материалы для изучения кеширования в Umbraco

Подборка официальной документации, статей и видео для Umbraco 18 и ASP.NET Core.
Рекомендуемый порядок — сверху вниз. Наш практический контекст описан в [CACHING.md](./CACHING.md).

## 1. Понять картину целиком

| Материал | Формат | Зачем |
| --- | --- | --- |
| [Caching — обзор](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/caching) | документация | Какие подходы поддерживает Umbraco 18: Response Caching и Website Output Caching |
| [Caching primer — Umbraco Community](https://community.umbraco.com/docs/primers/caching/) | статья | Быстрое объяснение, какие слои кеша бывают и когда какой выбирать |
| [Caching in ASP.NET Core](https://learn.microsoft.com/aspnet/core/performance/caching/overview) | Microsoft Learn | База: in-memory, distributed, response, output caching и HybridCache |

## 2. Официальная документация Umbraco 18

### Кеш контента и собственный кеш приложения

- [Cache & Distributed Cache](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache) — `ICacheRefresher`, `DistributedCache`, инвалидация в load balanced окружении.
- [Accessing the Cache (AppCaches)](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/application-cache) — `RuntimeCache`, `RequestCache`, `IsolatedCaches` и DI.
- [Working with Caching: пример с тегами](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/examples/tags) — практика: кешируем и сбрасываем по `ContentPublishedNotification`.
- [Cache Seeding](https://docs.umbraco.com/umbraco-cms/18.latest/extend-your-project/server-side-extensions/cache/cache-seeding) — как прогреть ленивый published cache через `ISeedKeyProvider`.
- [Cache Settings](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/configuration/cache-settings) — `HybridCache`, настройки seeding и размеры батчей.

### Output caching и HTTP-кеш

- [Website Output Caching](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/caching/website-output-caching) — включение, TTL, теги, фильтры, эвикция, Redis и load balancing.
- [Output Caching для Content Delivery API](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/headless-and-apis/content-delivery-api/output-caching) — кеширование JSON-ответов штатного Delivery API.
- [Response Caching](https://docs.umbraco.com/umbraco-cms/18.latest/develop-with-umbraco/caching/response-caching) — заголовки `Cache-Control` для браузера и CDN.

## 3. Видео

- [Hybrid Cache changes everything — вебинар Umbraco](https://umbraco.com/webinars/hybrid-cache-changes-everything/) — как устроен новый HybridCache после Umbraco 15 и что важно учитывать разработчику.

## 4. Практика на нашем проекте

1. Найти страницы и фабрики, которые читают контент через `IPublishedContentQuery`: это штатный published cache Umbraco.
2. Разобрать `LiveContentClient`: `IMemoryCache`, TTL, отрицательное кеширование `404`.
3. Посмотреть `GameCatalog` и `InfoPageCatalog`: singleton-справочники из `App_Data`.
4. Для собственного тяжёлого вычисления попробовать `appCaches.RuntimeCache.GetCacheItem(...)` и сброс по `ContentPublishedNotification`.
5. На тестовом окружении включить `Website:OutputCache` и проверить, что админка и формы с antiforgery-токеном не попадают в кеш.
6. Для `/api/headless/v1` добавить output cache policy с vary-by по query-параметрам и инвалидацией при публикации контента.
