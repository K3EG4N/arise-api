using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Templates.Query.GetTemplateByCode
{
    public class GetTemplateByCodeQuery : IRequest<Result<GetTemplateByCodeResponse>>
    {
        public string Code { get; set; } = null!;
    }
}
