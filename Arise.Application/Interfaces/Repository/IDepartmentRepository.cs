using Arise.Domain.Entities;

namespace Arise.Application.Interfaces.Repository
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        Task<string> GenerateNextCodeAsync();
    }
}
