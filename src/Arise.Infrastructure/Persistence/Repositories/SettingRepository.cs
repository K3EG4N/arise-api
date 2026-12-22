using Arise.Application.DTOs.Setting;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arise.Infrastructure.Persistence.Repositories
{
    public class SettingRepository : Repository<Setting>, ISettingRepository
    {
        public SettingRepository(AriseDbContext context) : base(context) { }

        public async Task<List<GetSettingByCodeDTO>> GetSettingByCodeAsync(List<string> codes, CancellationToken ct)
        {
            return await _context.Settings
                .Where(x => x.DeletedAt == null
                         && x.SettingCategory.DeletedAt == null
                         && codes.Contains(x.SettingCategory.Code))
                .Select(x => new GetSettingByCodeDTO
                {
                    Key = x.Key,
                    Value = x.Value
                })
                .ToListAsync(ct);
        }
    }
}
