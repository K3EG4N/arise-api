using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Countries.Query
{
    public class GetAllCountriesQuery : IRequest<Result<List<GetAllCountriesResponse>>> { }
}
