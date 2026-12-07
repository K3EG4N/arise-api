using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Areas.Query.Options
{
    public class GetAreaOptionsQueryHandler : IRequestHandler<GetAreaOptionsQuery, Result<List<SelectOptions>>>
    {
        private readonly IRepository<Area> _areaRepository;

        public GetAreaOptionsQueryHandler(IRepository<Area> areaRepository)
        {
            _areaRepository = areaRepository;
        }

        public async Task<Result<List<SelectOptions>>> Handle(GetAreaOptionsQuery request, CancellationToken cancellationToken)
        {
            var areas = await _areaRepository.GetAllAsync(
                x => x.DeletedAt == null && (request.DepartmentId == null || x.DepartmentId == request.DepartmentId),
                orderBy: x => x.OrderBy(x => x.Name));

            return Result<List<SelectOptions>>.Success([.. areas.Select(x => new SelectOptions()
            {
                Key = x.AreaId,
                Name = x.Name,
                Description = x.Description
            })]);
        }
    }
}
