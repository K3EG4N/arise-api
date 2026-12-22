namespace Arise.Application.Features.Countries.Query
{
    public class GetAllCountriesResponse
    {
        public Guid CountryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? PhoneCode { get; set; }
    }
}
