using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Settings.Query.GetByCode
{
    public class GetSettingByCodeQuery : IRequest<Result<Dictionary<string, List<string>>>>
    {
        public List<string> Codes { get; set; } = null!;
    }
}
