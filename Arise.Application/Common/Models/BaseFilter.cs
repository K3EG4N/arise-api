namespace Arise.Application.Common.Models
{
    public class BaseFilter
    {
        public int PageSize { get; set; } = 10;
        public int Page { get; set; } = 1;
        public string? Search { get; set; }
    }
}
