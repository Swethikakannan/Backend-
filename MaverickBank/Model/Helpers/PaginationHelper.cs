using MaverickBank.Model.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MaverickBank.Model.Helpers
{
    public static class PaginationHelper
    {
        public static PagedResult<T> GetPagedResult<T>(IEnumerable<T> source, int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var totalItems = source.Count();
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            return new PagedResult<T>
            {
                TotalItems = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Items = items
            };

        }
    }
}
