namespace Arise.Application.Common.Models
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; set; } = [];
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Count => Items.Count;
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(Total / (double)PageSize) : 0;

        public static PagedResult<T> FromSkipTake(IReadOnlyList<T> items, int total, int skip, int take)
        {
            return new PagedResult<T>
            {
                Items = items,
                Total = total,
                Page = take > 0 ? (skip / take) + 1 : 1,
                PageSize = take
            };
        }
    }
}
