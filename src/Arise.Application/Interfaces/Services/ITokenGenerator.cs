using Arise.Domain.Entities;

namespace Arise.Application.Interfaces.Services
{
    public interface ITokenGenerator
    {
        string Generate(User user, List<string> roles);
    }
}
