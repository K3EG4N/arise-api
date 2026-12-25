using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Resources;
using Arise.Domain.Constants;
using Arise.Application.Common.Enums;
using MediatR;
using Arise.Application.Interfaces.Services;

namespace Arise.Application.Features.Templates.Query.GetTemplateByCode
{
    public class GetTemplateByCodeQueryHandler : IRequestHandler<GetTemplateByCodeQuery, Result<GetTemplateByCodeResponse>>
    {
        private readonly IFileStorageService _storageService;
        private readonly ISettingRepository _settingRepository;

        public GetTemplateByCodeQueryHandler(
            IFileStorageService storageService,
            ISettingRepository settingRepository
        )
        {
            _storageService = storageService;
            _settingRepository = settingRepository;
        }

        public async Task<Result<GetTemplateByCodeResponse>> Handle(GetTemplateByCodeQuery request, CancellationToken ct)
        {
            var configuration = await _settingRepository.GetSettingByCodeAsync([SETTING_CODES.TEMPLATES], ct);

            var path = configuration.FirstOrDefault(x => x.Key.Equals(request.Code, StringComparison.OrdinalIgnoreCase))?.Value;

            if (path == null)
            {
                return Result<GetTemplateByCodeResponse>.Failure(Messages.Template_Not_Fount_Content, ErrorType.NotFound);
            }

            var content = await _storageService.DownloadASync(path, ct);

            if (content == null)
            {
                return Result<GetTemplateByCodeResponse>.Failure(Messages.Template_Not_Fount_Content, ErrorType.NotFound);
            }

            return Result<GetTemplateByCodeResponse>.Success(new()
            {
                Content = content,
                ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                FileName = Path.GetFileName(path)
            });
        }
    }
}
