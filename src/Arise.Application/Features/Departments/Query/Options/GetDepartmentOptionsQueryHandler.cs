using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Departments.Query.Options
{
    public class GetDepartmentOptionsQueryHandler : IRequestHandler<GetDepartmentOptionsQuery, Result<List<SelectOptions>>>
    {
        private readonly IRepository<Department> _departmentRepository;

        public GetDepartmentOptionsQueryHandler(IRepository<Department> departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Result<List<SelectOptions>>> Handle(GetDepartmentOptionsQuery request, CancellationToken cancellationToken)
        {
            var departments = await _departmentRepository.GetAllAsync(x => x.DeletedAt == null, orderBy: x => x.OrderBy(x => x.Name));

            return Result<List<SelectOptions>>.Success([.. departments.Select(x => new SelectOptions()
            {
                Key = x.DepartmentId,
                Name = x.Name,
                Description = x.Description
            })]);
        }
    }
}
