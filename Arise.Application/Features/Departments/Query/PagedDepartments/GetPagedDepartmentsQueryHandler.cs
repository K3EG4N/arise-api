using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;
using System.Linq.Expressions;

namespace Arise.Application.Features.Departments.Query.PagedDepartments
{
    public class GetPagedDepartmentsQueryHandler : IRequestHandler<GetPagedDepartmentsQuery, Result<PagedResult<GetPagedDepartmentsResponse>>>
    {
        private readonly IRepository<Department> _departmentRepository;

        public GetPagedDepartmentsQueryHandler(IRepository<Department> departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Result<PagedResult<GetPagedDepartmentsResponse>>> Handle(GetPagedDepartmentsQuery request, CancellationToken ct)
        {
            Expression<Func<Department, bool>> query = x => x.DeletedAt == null &&
                  (string.IsNullOrEmpty(request.Search) || x.Name.ToLower().Contains(request.Search.ToLower()) || x.Code.ToLower().Contains(request.Search.ToLower()));

            var departments = await _departmentRepository.GetAllAsync(query,
                   orderBy: x => x.OrderBy(x => x.Code),
                   skip: request.Page,
                   take: request.PageSize);

            var total = await _departmentRepository.CountAsync(query);

            var items = departments.Select(x => new GetPagedDepartmentsResponse()
            {
                DepartmentId = x.DepartmentId,
                Name = x.Name,
                Code = x.Code,
                Description = x.Description
            }).ToList();

            return Result<PagedResult<GetPagedDepartmentsResponse>>.Success(PagedResult<GetPagedDepartmentsResponse>.FromSkipTake(
                items,
                total,
                request.Page,
                request.PageSize
            ));
        }
    }
}
