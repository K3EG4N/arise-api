using FluentValidation;

namespace Arise.Application.Features.Departments.Command.Update
{
    public class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
    {
        public UpdateDepartmentCommandValidator()
        {
            RuleFor(x => x.DepartmentId)
                .NotEmpty().WithMessage("El departamento es requerido.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del departamento es requerido.");
        }
    }
}
