using FluentValidation;

namespace Arise.Application.Features.Positions.Command.Create
{
    public class CreatePositionCommandValidator : AbstractValidator<CreatePositionCommand>
    {
        public CreatePositionCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del puesto es requerido.");

            RuleFor(x => x.AreaId)
                .NotEmpty().WithMessage("El área es requerida.");
        }
    }
}
