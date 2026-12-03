using Arise.Application.DTOs.Team;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arise.Infrastructure.Persistence.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly AriseDbContext _context;

        public TeamRepository(AriseDbContext context)
        {
            _context = context;
        }

        public async Task<TeamPagedDataDTO> GetPagedAsync(
            int page,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var query = _context.Teams
                .AsNoTracking()
                .Where(x => x.DeletedAt == null);

            var total = await query.CountAsync(cancellationToken);

            // 1. Página de equipos
            var teams = await query
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new { x.TeamId, x.Name })
                .ToListAsync(cancellationToken);

            var teamIds = teams.Select(t => t.TeamId).ToList();

            // 2. Líderes vigentes de esos equipos
            var leaders = await _context.TeamLeaders
                .AsNoTracking()
                .Where(l => teamIds.Contains(l.TeamId)
                         && l.DeletedAt == null
                         && l.ValidFrom <= today
                         && (l.ValidTo == null || l.ValidTo >= today))
                .Select(l => new
                {
                    l.TeamId,
                    l.TeamLeaderId,
                    l.EmployeeId,
                    l.Type,
                    l.ValidFrom,
                    l.ValidTo,
                    l.Employee.FirstName,
                    l.Employee.MiddleName,
                    l.Employee.PaternalLastName,
                    l.Employee.MaternalLastName,
                    l.Employee.Photo
                })
                .ToListAsync(cancellationToken);

            // 3. Miembros vigentes de esos equipos
            var members = await _context.TeamMembers
                .AsNoTracking()
                .Where(m => teamIds.Contains(m.TeamId)
                         && m.DeletedAt == null
                         && m.ValidFrom <= today
                         && (m.ValidTo == null || m.ValidTo >= today))
                .Select(m => new
                {
                    m.TeamId,
                    m.TeamMemberId,
                    m.EmployeeId,
                    m.Employee.FirstName,
                    m.Employee.MiddleName,
                    m.Employee.PaternalLastName,
                    m.Employee.MaternalLastName,
                    m.Employee.Photo
                })
                .ToListAsync(cancellationToken);

            // Líder efectivo por equipo: el interino tiene prioridad sobre el titular
            var leaderByTeam = leaders
                .GroupBy(l => l.TeamId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(l => l.Type == TeamLeaderType.Interim).First());

            var membersByTeam = members.ToLookup(m => m.TeamId);

            // Armado final
            var items = teams.Select(t => new TeamDetailsDTO
            {
                TeamId = t.TeamId,
                Name = t.Name,

                Leader = leaderByTeam.TryGetValue(t.TeamId, out var l)
                    ? new TeamLeaderDetailsDTO
                    {
                        TeamLeaderId = l.TeamLeaderId,
                        EmployeeId = l.EmployeeId,
                        Name = FullName(l.FirstName, l.MiddleName, l.PaternalLastName, l.MaternalLastName),
                        Photo = l.Photo,
                        ValidFrom = l.ValidFrom,
                        ValidTo = l.ValidTo
                    }
                    : null,

                Members = membersByTeam[t.TeamId]
                    .Select(m => new TeamMemberDetailsDTO
                    {
                        TeamMemberId = m.TeamMemberId,
                        EmployeeId = m.EmployeeId,
                        Name = FullName(m.FirstName, m.MiddleName, m.PaternalLastName, m.MaternalLastName),
                        Photo = m.Photo
                    })
                    .ToList()
            }).ToList();

            return new TeamPagedDataDTO
            {
                Items = items,
                Total = total
            };
        }

        private static string FullName(params string?[] parts) =>
            string.Join(" ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
    }
}