using FluentValidation;

namespace Arise.Application.Features.Departments.Command.Create
{
    public class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
    {
        public CreateDepartmentCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del departamento es requerido.");
        }
    }
}
