using Arise.Application.DTOs.Team;

namespace Arise.Application.Interfaces.Repository
{
    public interface ITeamRepository
    {
        Task<TeamPagedDataDTO> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    }
}
