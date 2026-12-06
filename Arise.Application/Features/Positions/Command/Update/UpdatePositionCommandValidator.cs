using FluentValidation;

namespace Arise.Application.Features.Positions.Command.Update
{
    public class UpdatePositionCommandValidator : AbstractValidator<UpdatePositionCommand>
    {
        public UpdatePositionCommandValidator()
        {
            RuleFor(x => x.PositionId)
                .NotEmpty().WithMessage("El puesto es requerido.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del puesto es requerido.");

            RuleFor(x => x.AreaId)
                .NotEmpty().WithMessage("El área es requerida.");
        }
    }
}
