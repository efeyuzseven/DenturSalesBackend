
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D1_Tech.Core.Utilities.PagesList
{
    public class PagedList<TEntity> : IPagedList<TEntity>
    {
        public int PageNumber { get; }

        public int PageSize { get; }

        public int TotalCount { get; }

        public int TotalPages { get; }

        public bool HasPreviousPage => PageNumber > 1;

        public bool HasNextPage => PageNumber < TotalPages ;

        public IReadOnlyList<TEntity> Items { get; }

        public PagedList(int pageNumber, int pageSize, int totalCount, int totalPages, IReadOnlyList<TEntity> items)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = totalCount;
            TotalPages = totalPages;
            Items = items;
        }
    }
}
