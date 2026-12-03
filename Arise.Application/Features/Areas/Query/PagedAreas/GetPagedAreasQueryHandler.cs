using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Features.Employees.Queries.PagedEmployees;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;
using System.Linq.Expressions;

namespace Arise.Application.Features.Areas.Query.PagedAreas
{
    public class GetPagedAreasQueryHandler : IRequestHandler<GetPagedAreasQuery, Result<PagedResult<GetPagedAreasResponse>>>
    {
        private readonly IRepository<Area> _areaRepository;

        public GetPagedAreasQueryHandler(IRepository<Area> areaRepository)
        {
            _areaRepository = areaRepository;
        }

        public async Task<Result<PagedResult<GetPagedAreasResponse>>> Handle(GetPagedAreasQuery request, CancellationToken ct)
        {
            Expression<Func<Area, bool>> query = x => x.DeletedAt == null &&
                  (string.IsNullOrEmpty(request.Search) || x.Name.ToLower().Contains(request.Search.ToLower()) || x.Code.ToLower().Contains(request.Search.ToLower()));

            var areas = await _areaRepository.GetAllAsync(query, 
                   orderBy: x => x.OrderBy(x => x.Code),
                   skip: request.Page,
                   take: request.PageSize,
                   includes: x => x.Department);

            var total = await _areaRepository.CountAsync(query);

            var items = areas.Select(x => new GetPagedAreasResponse()
            {
                AreaId = x.AreaId,
                Name = x.Name,
                Code = x.Code,
                DepartmentId = x.DepartmentId,
                Department = x.Department.Name,
                Description = x.Description
            }).ToList();

            return Result<PagedResult<GetPagedAreasResponse>>.Success(PagedResult<GetPagedAreasResponse>.FromSkipTake(
                items,
                total,
                request.Page,
                request.PageSize
            ));
        }
    }
}
