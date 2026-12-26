namespace Arise.Application.Common.Models
{
    public class BaseFilter
    {
        public int Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string? Search { get; set; }
    }
}
