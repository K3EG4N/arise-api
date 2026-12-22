using FluentValidation;

namespace Arise.Application.Features.Employees.Queries.ValidateDni
{
    public class ValidateEmployeeDniQueryValidator : AbstractValidator<ValidateEmployeeDniQuery>
    {
        public ValidateEmployeeDniQueryValidator()
        {
            RuleFor(x => x.Dni)
                .NotEmpty()
                    .WithMessage("El DNI es requerido.")
                .Length(8)
                    .WithMessage("El DNI debe tener 8 dígitos.")
                .Matches(@"^\d{8}$")
                    .WithMessage("El DNI solo debe contener números.");
        }
    }
}
