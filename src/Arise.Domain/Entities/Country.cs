using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class Country : BaseEntity
    {
        public Guid CountryId { get; set; }
        public string Name { get; set; } = null!;
        public string IsoCode { get; set; } = null!;
        public string IsoCode3 { get; set; } = null!;
        public string? PhoneCode { get; set; }
    }
}
