using Arise.Application.Resources;
using FluentValidation;

namespace Arise.Application.Features.Templates.Query.GetTemplateByCode
{
    public class GetTemplateByCodeValidator : AbstractValidator<GetTemplateByCodeQuery>
    {
        public GetTemplateByCodeValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage(Messages.Template_Code_Not_Found);
        }
    }
}
