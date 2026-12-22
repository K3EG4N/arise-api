using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Employees.Queries.ValidateDni
{
    public class ValidateEmployeeDniQuery : IRequest<Result>
    {
        public string Dni;

        public ValidateEmployeeDniQuery(string dni)
        {
            Dni = dni;
        }
    }
}
