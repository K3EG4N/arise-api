using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Countries.Query
{
    public class GetAllCountriesQueryHandler : IRequestHandler<GetAllCountriesQuery, Result<List<GetAllCountriesResponse>>>
    {
        private readonly IRepository<Country> _countryRepository;

        public GetAllCountriesQueryHandler(IRepository<Country> countryRepository)
        {
            _countryRepository = countryRepository;
        }

        public async Task<Result<List<GetAllCountriesResponse>>> Handle(GetAllCountriesQuery request, CancellationToken cancellationToken)
        {
            var countries = await _countryRepository.GetAllAsync(x => x.DeletedAt == null, orderBy: x => x.OrderBy(x => x.Name));

            return Result<List<GetAllCountriesResponse>>.Success([.. countries.Select(x => new GetAllCountriesResponse()
            {
                CountryId = x.CountryId,
                Name = x.Name,
                Code = x.IsoCode,
                PhoneCode = x.PhoneCode
            })]);
        }
    }
}
