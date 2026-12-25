using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;
using System.Linq.Expressions;

namespace Arise.Application.Features.Teams.Query.PagedTeams
{
    public class GetPagedTeamsQueryHandler : IRequestHandler<GetPagedTeamsQuery, Result<PagedResult<GetPagedTeamsResponse>>>
    {
        private readonly IRepository<Team> _teamRepository;
        private readonly IRepository<TeamMember> _teamMembersRepository;
        private readonly IRepository<TeamLeader> _teamLeadersRepository;
        private readonly IFileStorageService _fileStorageService;

        public GetPagedTeamsQueryHandler(
            IRepository<Team> teamRepository,
            IRepository<TeamMember> teamMembersRepository,
            IRepository<TeamLeader> teamLeadersRepository,
            IFileStorageService fileStorageService)
        {
            _teamRepository = teamRepository;
            _teamMembersRepository = teamMembersRepository;
            _teamLeadersRepository = teamLeadersRepository;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<PagedResult<GetPagedTeamsResponse>>> Handle(GetPagedTeamsQuery request, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var teams = await _teamRepository.GetAllAsync(
                t => t.DeletedAt == null && (request.Search == null || t.Name.Contains(request.Search)),
                orderBy: q => q.OrderBy(t => t.Name),
                skip: request.Page,
                take: request.PageSize);

            var total = await _teamRepository.CountAsync(t => t.DeletedAt == null);

            var teamIds = teams.Select(t => t.TeamId).ToList();

            var leaders = await _teamLeadersRepository.GetAllAsync(
                l => teamIds.Contains(l.TeamId)
                  && l.DeletedAt == null
                  && l.ValidFrom <= today
                  && (l.ValidTo == null || l.ValidTo >= today),
                includes: l => l.Employee);

            var members = await _teamMembersRepository.GetAllAsync(
                m => teamIds.Contains(m.TeamId)
                  && m.DeletedAt == null
                  && m.ValidFrom <= today
                  && (m.ValidTo == null || m.ValidTo >= today),
                includes: m => m.Employee);

            var leaderByTeam =
                (from l in leaders
                 group l by l.TeamId into g
                 select g.OrderByDescending(x => x.Type).First())
                .ToDictionary(l => l.TeamId);

            var items =
                (from t in teams
                 join m in members on t.TeamId equals m.TeamId into tm
                 let leader = leaderByTeam.GetValueOrDefault(t.TeamId)
                 let teamMembers =
                     (from member in tm
                      orderby member.Employee.FirstName, member.Employee.PaternalLastName
                      select new TeamMembersDTO
                      {
                          MemberId = member.EmployeeId,
                          Name = $"{member.Employee.FirstName} {member.Employee.PaternalLastName}",
                          Photo = _fileStorageService.GetUrl(member.Employee.Photo)
                      }).ToList()
                 select new GetPagedTeamsResponse
                 {
                     TeamId = t.TeamId,
                     Name = t.Name,
                     TeamLeaderId = leader?.EmployeeId ?? Guid.Empty,
                     LeaderName = leader == null
                         ? string.Empty
                         : $"{leader.Employee.FirstName} {leader.Employee.PaternalLastName}",
                     Members = teamMembers,
                     CountMembers = teamMembers.Count
                 }).ToList();

            return Result<PagedResult<GetPagedTeamsResponse>>.Success(
                PagedResult<GetPagedTeamsResponse>.FromSkipTake(items, total, request.Page, request.PageSize));
        }
    }
}
