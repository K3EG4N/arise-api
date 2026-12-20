using Arise.Domain.Entities;

namespace Arise.Application.Interfaces.Repository
{
    public interface IPositionRepository : IRepository<Position>
    {
        Task<string> GenerateNextCodeAsync();
    }
}
