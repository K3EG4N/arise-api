using Arise.Application.Interfaces.Services;

namespace Arise.Functions.Services
{
    public class SystemUserService : ICurrentUserService
    {
        public Guid? UserId => null;
        public IEnumerable<string> Roles => [];
    }
}
