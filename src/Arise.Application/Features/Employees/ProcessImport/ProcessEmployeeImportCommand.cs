using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Employees.ProcessImport
{
    public class ProcessEmployeeImportCommand : IRequest<Result>
    {
        public Guid ImportJobId { get; set; }
    }
}
