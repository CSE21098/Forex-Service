namespace ForexService.Helpers
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Data { get; set; } = [];
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    public static class PaginationHelper
    {
        public static async Task<PagedResult<T>> PaginateAsync<T>(
            IQueryable<T> query, int page, int pageSize)
        {
            var total = query.Count();
            var data = await Task.FromResult(
                query.Skip((page - 1) * pageSize).Take(pageSize).ToList()
            );
            return new PagedResult<T> { Data = data, TotalCount = total, Page = page, PageSize = pageSize };
        }
    }
}
