using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;
using System.Linq.Expressions;

namespace Arise.Application.Features.Positions.Query.PagedPositions
{
    public class GetPagedPositionsQueryHandler : IRequestHandler<GetPagedPositionsQuery, Result<PagedResult<GetPagedPositionsResponse>>>
    {
        private readonly IRepository<Position> _positionRepository;

        public GetPagedPositionsQueryHandler(IRepository<Position> positionRepository)
        {
            _positionRepository = positionRepository;
        }

        public async Task<Result<PagedResult<GetPagedPositionsResponse>>> Handle(GetPagedPositionsQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<Position, bool>> predicate = (x => x.DeletedAt == null &&
                (string.IsNullOrEmpty(request.Search) || x.Name.ToLower().Contains(request.Search.ToLower()) || x.Code.ToLower().Contains(request.Search.ToLower())));

            var positions = await _positionRepository.GetAllAsync(
                predicate,
                skip: request.Page,
                take: request.PageSize,
                includes: x => x.Area,
                orderBy: x => x.OrderBy(x => x.Code)
            );

            var total = await _positionRepository.CountAsync(predicate);

            var items = positions.Select(x => new GetPagedPositionsResponse()
            {
                PositionId = x.PositionId,
                Name = x.Name,
                Code = x.Code,
                Description = x.Description,
                AreaId = x.AreaId,
                Area = x.Area.Name
            }).ToList();

            return Result<PagedResult<GetPagedPositionsResponse>>.Success(PagedResult<GetPagedPositionsResponse>.FromSkipTake(
                items,
                total,
                request.Page,
                request.PageSize
            ));
        }
    }
}
