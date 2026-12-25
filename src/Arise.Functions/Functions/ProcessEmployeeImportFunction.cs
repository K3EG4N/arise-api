using Arise.Application.Features.Employees.ProcessImport;
using MediatR;
using Microsoft.Azure.Functions.Worker;

namespace Arise.Functions.Functions
{
    public class ProcessEmployeeImportFunction
    {
        private readonly IMediator _mediator;

        public ProcessEmployeeImportFunction(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Function("ProcessEmployeeImport")]
        public async Task Run([QueueTrigger("employee-imports", Connection = "QueueStorage")] string jobId, CancellationToken ct)
        {
            var cmd = new ProcessEmployeeImportCommand
            {
                ImportJobId = Guid.Parse(jobId)
            };

            await _mediator.Send(cmd, ct);
        }
    }
}
