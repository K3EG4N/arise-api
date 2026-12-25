using Arise.Application.Resources;
using FluentValidation;

namespace Arise.Application.Features.Imports.Command.Create
{
    public class CreateImportValidator : AbstractValidator<CreateImportCommand>
    {
        public CreateImportValidator()
        {
            RuleFor(x => x.File).NotEmpty().WithMessage(Messages.File_Not_Load);
        }
    }
}
