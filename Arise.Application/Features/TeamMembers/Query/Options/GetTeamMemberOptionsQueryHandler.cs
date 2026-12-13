using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Helpers;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Constants;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.TeamMembers.Query.Options
{
    public class GetTeamMemberOptionsQueryHandler : IRequestHandler<GetTeamMemberOptionsQuery, Result<List<SelectOptions>>>
    {
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IRepository<TeamLeader> _teamLeaderRepository;
        private readonly IRepository<TeamMember> _teamMemberRepository;

        public GetTeamMemberOptionsQueryHandler(
            IRepository<Employee> employeeRepository, 
            IRepository<TeamLeader> teamLeaderRepository, 
            IRepository<TeamMember> teamMemberRepository
        )
        {
            _employeeRepository = employeeRepository;
            _teamLeaderRepository = teamLeaderRepository;
            _teamMemberRepository = teamMemberRepository;
        }

        public async Task<Result<List<SelectOptions>>> Handle(GetTeamMemberOptionsQuery request, CancellationToken cancellationToken)
        {
            var notAllowedEmployeeIds = await _teamLeaderRepository.GetAllAsync(tl => tl.DeletedAt != null);

            var notRepeatedEmployeeIds = await _teamMemberRepository.GetAllAsync(tm => tm.DeletedAt != null);

            var employees = await _employeeRepository.GetAllAsync(
                predicate: e => e.DeletedAt == null && 
                    e.Status.Code == EMPLOYEE_STATUS_CODE.ACTIVE &&
                    (request.Search == null || e.FirstName.Contains(request.Search) || e.PaternalLastName.Contains(request.Search)) &&
                    !notAllowedEmployeeIds.Select(tl => tl.EmployeeId).Contains(e.EmployeeId) && 
                    !notRepeatedEmployeeIds.Select(tm => tm.EmployeeId).Contains(e.EmployeeId),
                orderBy: q => q.OrderBy(e => e.FirstName).ThenBy(e => e.PaternalLastName),
                take: request.Take,
                includes: t => t.Status
            );

            var options = employees.Select(e => new SelectOptions
            {
                Key = e.EmployeeId,
                Name = StringHelper.BuildFullName(e.FirstName, e.MiddleName, e.PaternalLastName, e.MaternalLastName)
            }).ToList();

            return Result<List<SelectOptions>>.Success(options);
        }
    }
}
