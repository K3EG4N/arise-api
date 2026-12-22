using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Helpers;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Constants;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.TeamLeaders.Query.Leaders.Options
{
    public class GetLeaderOptionsQueryHandler : IRequestHandler<GetLeaderOptionsQuery, Result<List<SelectOptions>>>
    {
        private readonly IRepository<Position> _positionRepository;
        private readonly IRepository<TeamLeader> _teamLeaderRepository;
        private readonly IRepository<Employee> _employeeRepository;

        public GetLeaderOptionsQueryHandler(
            IRepository<Position> positionRepository, 
            IRepository<TeamLeader> teamLeaderRepository, 
            IRepository<Employee> employeeRepository
        )
        {
            _positionRepository = positionRepository;
            _teamLeaderRepository = teamLeaderRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<Result<List<SelectOptions>>> Handle(GetLeaderOptionsQuery request, CancellationToken cancellationToken)
        {
            var leadersToExclude = await _teamLeaderRepository.GetAllAsync(tl => tl.DeletedAt == null);
            
            var leadersIds = leadersToExclude.Select(l => l.EmployeeId).ToList();

            var allowedPositions = await _positionRepository.GetAllAsync(p => p.DeletedAt == null && p.IsLeadership);

            var positionsIds = allowedPositions.Select(p => p.PositionId).ToList();

            var employees = await _employeeRepository.GetAllAsync(
                predicate: e => e.DeletedAt == null &&
                     (request.Search == null || e.FirstName.Contains(request.Search) || e.PaternalLastName.Contains(request.Search)) &&
                     e.PositionId != null &&
                     positionsIds.Contains(e.PositionId.Value) &&
                     !leadersIds.Contains(e.EmployeeId) &&
                     e.Status.Code == EMPLOYEE_STATUS_CODE.ACTIVE,
                orderBy: q => q.OrderBy(e => e.FirstName).ThenBy(e => e.PaternalLastName),
                includes: i => i.Status
            );

            return Result<List<SelectOptions>>.Success(employees.Select(e => new SelectOptions
            {
                Key = e.EmployeeId,
                Name = StringHelper.BuildFullName(e.FirstName, e.MiddleName, e.PaternalLastName, e.MaternalLastName)
            }).ToList());
        }
    }
}
