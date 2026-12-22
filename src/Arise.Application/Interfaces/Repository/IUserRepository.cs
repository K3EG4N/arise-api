using Arise.Domain.Entities;

namespace Arise.Application.Interfaces.Repository
{
    public interface IUserRepository : IRepository<User>
    {
        Task<string> GenerateUsernameAsync(string firstName, string paternalLastName, CancellationToken ct = default);
    }
}
