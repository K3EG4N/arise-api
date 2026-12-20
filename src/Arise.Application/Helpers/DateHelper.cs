namespace Arise.Application.Helpers
{
    public class DateHelper
    {
        public static string ToDayMonthYear(DateOnly date)
        {
            return date.ToString("dd/MM/yyyy");
        }
    }
}
