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
        private readonly IRepository<TeamLeader> _teamLeaderRepository;

        public GetPagedPositionsQueryHandler(
            IRepository<Position> positionRepository,
            IRepository<TeamLeader> teamLeaderRepository)
        {
            _positionRepository = positionRepository;
            _teamLeaderRepository = teamLeaderRepository;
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

            var today = DateOnly.FromDateTime(DateTime.Today);
            var positionIds = positions.Select(x => x.PositionId).ToList();

            var leaders = await _teamLeaderRepository.GetAllAsync(
                l => l.DeletedAt == null &&
                    l.ValidFrom <= today &&
                    (l.ValidTo == null || l.ValidTo >= today) &&
                    l.Employee.PositionId != null &&
                    positionIds.Contains(l.Employee.PositionId.Value),
                includes: l => l.Employee
            );

            var activeLeaders = leaders
                .GroupBy(l => l.Employee.PositionId!.Value)
                .ToDictionary(g => g.Key, g => g.Select(l => l.EmployeeId).Distinct().Count());

            var items = positions.Select(x => new GetPagedPositionsResponse()
            {
                PositionId = x.PositionId,
                Name = x.Name,
                Code = x.Code,
                Description = x.Description,
                AreaId = x.AreaId,
                Area = x.Area.Name,
                IsLeadership = x.IsLeadership,
                ActiveLeadersCount = activeLeaders.GetValueOrDefault(x.PositionId)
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
