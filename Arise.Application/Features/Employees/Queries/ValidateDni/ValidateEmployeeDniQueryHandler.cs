using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Employees.Queries.ValidateDni
{
    public class ValidateEmployeeDniQueryHandler : IRequestHandler<ValidateEmployeeDniQuery, Result>
    {
        private readonly IRepository<Employee> _employeeRepository;

        public ValidateEmployeeDniQueryHandler(IRepository<Employee> employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Result> Handle(ValidateEmployeeDniQuery request, CancellationToken ct) 
        {
            var existEmployee = await _employeeRepository.AnyAsync(x => x.Dni == request.Dni && x.DeletedAt == null);

            Thread.Sleep(2000);

            if (existEmployee)
            {
                return Result.Failure("El dni ya se encuentra registrado.", ErrorType.Conflict);
            }

            return Result.Success("El DNI está disponible.");
        }
    }
}
