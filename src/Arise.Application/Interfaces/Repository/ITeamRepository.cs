using Arise.Application.DTOs.Team;

namespace Arise.Application.Interfaces.Repository
{
    public interface ITeamRepository
    {
        Task<TeamPagedDataDTO> GetPagedAsync(int skip, int take, CancellationToken cancellationToken);
    }
}
