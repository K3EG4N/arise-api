using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Roles.Query
{
    public class GetRoleOptionsQuery : IRequest<Result<List<SelectOptions>>> { }
}
