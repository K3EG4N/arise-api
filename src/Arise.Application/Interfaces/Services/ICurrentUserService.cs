namespace Arise.Application.Interfaces.Services
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }
        IEnumerable<string> Roles { get; }
    }
}
