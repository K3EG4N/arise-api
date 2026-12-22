using Arise.Application.DTOs.Setting;

namespace Arise.Application.Interfaces.Repository
{
    public interface ISettingRepository
    {
        Task<List<GetSettingByCodeDTO>> GetSettingByCodeAsync(List<string> codes, CancellationToken ct);
    }
}
