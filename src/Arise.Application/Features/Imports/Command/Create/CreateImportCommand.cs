using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Imports.Command.Create
{
    public class CreateImportCommand : IRequest<Result>
    {
        public FileUpload File { get; set; } = null!;
        public ImportType Type { get; set; }
    }
}
