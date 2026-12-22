using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Areas.Query.Options
{
    public class GetAreaOptionsQuery : IRequest<Result<List<SelectOptions>>>
    {
        public Guid? DepartmentId { get; set; }
    }
}
