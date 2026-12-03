using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arise.Infrastructure.Persistence.Repositories
{
    public class AreaRepository : Repository<Area>, IAreaRepository
    {
        public AreaRepository(AriseDbContext context) : base(context) { }

        public async Task<string> GenerateNextCodeAsync()
        {
            var last = await _context.Areas.OrderByDescending(x => x.Code).FirstOrDefaultAsync();

            var nextNumber = last is null
                ? 1
                : int.Parse(last.Code[1..]) + 1;

            return $"A{nextNumber:D3}";
        }
    }
}
