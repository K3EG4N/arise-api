using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Employees.Queries.PagedEmployees
{
    public class GetPagedEmployeesQuery : BaseFilter, IRequest<Result<PagedResult<GetPagedEmployeesResponse>>> 
    {
        public List<string>? Status { get; set; }
        public List<Gender>? Genders { get; set; }
        public DateOnly? BirthDateFrom { get; set; }
        public DateOnly? BirthDateTo { get; set; }
        public List<Guid>? DepartmentId { get; set; }
        public List<Guid>? AreaId { get; set; }
        public List<Guid>? PositionId { get; set; }
    }
}
