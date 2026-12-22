using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Positions.Query.Options
{
    public class GetPositionOptionsQueryHandler : IRequestHandler<GetPositionOptionsQuery, Result<List<SelectOptions>>>
    {
        private readonly IRepository<Position> _positionRepository;

        public GetPositionOptionsQueryHandler(IRepository<Position> positionRepository)
        {
            _positionRepository = positionRepository;
        }

        public async Task<Result<List<SelectOptions>>> Handle(GetPositionOptionsQuery request, CancellationToken cancellationToken)
        {
            var positions = await _positionRepository.GetAllAsync(
                x => x.DeletedAt == null && (request.AreaId == null || x.AreaId == request.AreaId),
                orderBy: x => x.OrderBy(x => x.Name));

            return Result<List<SelectOptions>>.Success([.. positions.Select(x => new SelectOptions()
            {
                Key = x.PositionId,
                Name = x.Name,
                Description = x.Description
            })]);
        }
    }
}
