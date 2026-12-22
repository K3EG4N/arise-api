using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Constants;
using MediatR;
using System.Text.Json;

namespace Arise.Application.Features.Settings.Query.PasswordPolicy
{
    public class GetPasswordPolicyQueryHandler : IRequestHandler<GetPasswordPolicyQuery, Result<GetPasswordPolicyResponse>>
    {
        private readonly ISettingRepository _settingRepository;

        public GetPasswordPolicyQueryHandler(ISettingRepository settingRepository)
        {
            _settingRepository = settingRepository;
        }

        public async Task<Result<GetPasswordPolicyResponse>> Handle(GetPasswordPolicyQuery request, CancellationToken cancellationToken)
        {
            var settings = await _settingRepository.GetSettingByCodeAsync([SETTING_CODES.PASSWORD_POLICY], cancellationToken);

            var values = settings
                .GroupBy(x => x.Key)
                .ToDictionary(g => g.Key, g => g.First().Value);

            Console.WriteLine(JsonSerializer.Serialize(values, new JsonSerializerOptions { WriteIndented = true }));

            bool GetBool(string key, bool def) =>
                values.TryGetValue(key, out var v) && bool.TryParse(v, out var b) ? b : def;

            int GetInt(string key, int def) =>
                values.TryGetValue(key, out var v) && int.TryParse(v, out var i) ? i : def;

            return Result<GetPasswordPolicyResponse>.Success(new GetPasswordPolicyResponse
            {
                MinLength = GetInt("MinLength", 8),
                RequireUppercase = GetBool("RequireUppercase", false),
                RequireLowercase = GetBool("RequireLowercase", false),
                RequireDigit = GetBool("RequireDigit", false),
                RequireSpecialChar = GetBool("RequireSpecialChar", false),
            });
        }
    }
}
