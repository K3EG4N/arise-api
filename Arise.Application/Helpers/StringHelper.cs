namespace Arise.Application.Helpers
{
    public class StringHelper
    {
        public static string JoinNonEmpty(params string?[] values)
        {
            return string.Join(" ", values.Where(v => !string.IsNullOrWhiteSpace(v)));
        }
    }
}
