using Arise.Application.DTOs.Team;
using Arise.Application.Interfaces.Repository;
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
            int skip,
            int take,
            CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var activeTeams =
                from t in _context.Teams.AsNoTracking()
                where t.DeletedAt == null
                select t;

            var total = await activeTeams.CountAsync(cancellationToken);

            var pagedTeams =
                (from t in activeTeams
                 orderby t.Name
                 select t)
                .Skip(skip)
                .Take(take);

            // Una sola consulta: equipos de la página + líder vigente + miembros vigentes
            var rows = await (
                from t in pagedTeams
                orderby t.Name
                select new
                {
                    t.TeamId,
                    t.Name,

                    // Líder efectivo: el interino (Type = 2) tiene prioridad sobre el titular
                    Leader = (
                        from l in _context.TeamLeaders
                        join e in _context.Employees on l.EmployeeId equals e.EmployeeId
                        where l.TeamId == t.TeamId
                           && l.DeletedAt == null
                           && l.ValidFrom <= today
                           && (l.ValidTo == null || l.ValidTo >= today)
                        orderby l.Type descending
                        select new
                        {
                            l.TeamLeaderId,
                            l.EmployeeId,
                            e.FirstName,
                            e.MiddleName,
                            e.PaternalLastName,
                            e.MaternalLastName,
                            e.Photo,
                            l.ValidFrom,
                            l.ValidTo
                        }).FirstOrDefault(),

                    Members = (
                        from m in _context.TeamMembers
                        join e in _context.Employees on m.EmployeeId equals e.EmployeeId
                        where m.TeamId == t.TeamId
                           && m.DeletedAt == null
                           && m.ValidFrom <= today
                           && (m.ValidTo == null || m.ValidTo >= today)
                        orderby e.FirstName, e.PaternalLastName
                        select new
                        {
                            m.TeamMemberId,
                            m.EmployeeId,
                            e.FirstName,
                            e.MiddleName,
                            e.PaternalLastName,
                            e.MaternalLastName,
                            e.Photo
                        }).ToList()
                })
                .ToListAsync(cancellationToken);

            var items =
                (from r in rows
                 select new TeamDetailsDTO
                 {
                     TeamId = r.TeamId,
                     Name = r.Name,
                     Leader = r.Leader == null ? null : new TeamLeaderDetailsDTO
                     {
                         TeamLeaderId = r.Leader.TeamLeaderId,
                         EmployeeId = r.Leader.EmployeeId,
                         Name = FullName(r.Leader.FirstName, r.Leader.MiddleName, r.Leader.PaternalLastName, r.Leader.MaternalLastName),
                         Photo = r.Leader.Photo,
                         ValidFrom = r.Leader.ValidFrom,
                         ValidTo = r.Leader.ValidTo
                     },
                     Members =
                        (from m in r.Members
                         select new TeamMemberDetailsDTO
                         {
                             TeamMemberId = m.TeamMemberId,
                             EmployeeId = m.EmployeeId,
                             Name = FullName(m.FirstName, m.MiddleName, m.PaternalLastName, m.MaternalLastName),
                             Photo = m.Photo
                         }).ToList()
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
