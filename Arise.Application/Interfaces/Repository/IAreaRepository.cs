using Arise.Domain.Entities;

namespace Arise.Application.Interfaces.Repository
{
    public interface IAreaRepository : IRepository<Area>
    {
        Task<string> GenerateNextCodeAsync();
    }
}
