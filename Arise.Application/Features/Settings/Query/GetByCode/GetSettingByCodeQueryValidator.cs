using FluentValidation;

namespace Arise.Application.Features.Settings.Query.GetByCode
{
    public class GetSettingByCodeQueryValidator : AbstractValidator<GetSettingByCodeQuery>
    {
        public GetSettingByCodeQueryValidator()
        {
            RuleFor(x => x.Codes)
                .NotEmpty().WithMessage("El código es requerido.");
        }
    }
}
