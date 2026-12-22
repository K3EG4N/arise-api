using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using MediatR;

namespace Arise.Application.Features.Settings.Query.GetByCode
{
    public class GetSettingByCodeQueryHandler : IRequestHandler<GetSettingByCodeQuery, Result<Dictionary<string, List<string>>>>
    {
        private readonly ISettingRepository _settingRepository;

        public GetSettingByCodeQueryHandler(ISettingRepository settingRepository)
        {
            _settingRepository = settingRepository;
        }

        public async Task<Result<Dictionary<string, List<string>>>> Handle(GetSettingByCodeQuery request, CancellationToken cancellationToken)
        {
            var settings = await _settingRepository.GetSettingByCodeAsync(request.Codes, cancellationToken);

            var grouped = settings
                .GroupBy(x => x.Key)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Value).ToList());

            return Result<Dictionary<string, List<string>>>.Success(grouped);
        }
    }
}
