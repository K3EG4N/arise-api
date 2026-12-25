namespace Arise.Application.Helpers
{
    public class StringHelper
    {
        public static string JoinNonEmpty(params string?[] values)
        {
            return string.Join(" ", values.Where(v => !string.IsNullOrWhiteSpace(v)));
        }

        public static string BuildFullName(string firstName, string? middleName, string paternalLastName, string? maternalLastName)
        {
            return JoinNonEmpty(firstName, middleName, paternalLastName, maternalLastName);
        }

        public static string? NullIfEmpty(string text) => string.IsNullOrEmpty(text) ? null : text;
    }
}
