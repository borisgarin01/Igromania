using System;
using System.Collections.Generic;
using Igromania.Web.ViewModels.Headless;

namespace Igromania.Web.Headless;

public static class HeadlessPaging
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public static PagedResponse<T> Create<T>(
        IReadOnlyList<T> items,
        int page,
        int pageSize,
        int totalItems)
    {
        int totalPages = totalItems == 0
            ? 0
            : (int)Math.Ceiling(totalItems / (double)pageSize);
        return new PagedResponse<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            HasNextPage = page < totalPages,
            HasPreviousPage = page > 1
        };
    }

    public static bool IsValid(int page, int pageSize) =>
        page >= 1 && pageSize >= 1 && pageSize <= MaxPageSize;
}
