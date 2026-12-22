using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arise.Infrastructure.Persistence.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private const int MaxAttempts = 10;

        public UserRepository(AriseDbContext context) : base(context) { }

        public async Task<string> GenerateUsernameAsync(string firstName, string paternalLastName, CancellationToken ct = default)
        {
            var prefix = Take(Normalize(firstName), 2) + Take(Normalize(paternalLastName), 3);

            for (var attempt = 0; attempt < MaxAttempts; attempt++)
            {
                var suffix = Convert.ToHexString(RandomNumberGenerator.GetBytes(3))[..5].ToLowerInvariant();
                var username = prefix + suffix;

                var exists = await _context.Users.AnyAsync(u => u.Username == username, ct);
                if (!exists)
                    return username;
            }

            throw new InvalidOperationException("No se pudo generar un nombre de usuario único.");
        }

        private static string Take(string value, int length) =>
            value.Length <= length ? value : value[..length];

        private static string Normalize(string value)
        {
            var decomposed = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);

            foreach (var c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                    continue;
                if (c is >= 'a' and <= 'z')
                    sb.Append(c);
            }

            return sb.ToString();
        }
    }
}
