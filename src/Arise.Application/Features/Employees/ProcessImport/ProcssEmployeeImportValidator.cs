using FluentValidation;

namespace Arise.Application.Features.Employees.ProcessImport
{
    public class ProcssEmployeeImportValidator : AbstractValidator<ProcessEmployeeImportCommand>
    {
        public ProcssEmployeeImportValidator()
        {
            RuleFor(x => x.ImportJobId).NotEmpty().WithMessage("Se debe enviar el id del job para ejecutarlo.");            
        }
    }
}
