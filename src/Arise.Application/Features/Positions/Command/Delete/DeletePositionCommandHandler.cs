using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Positions.Command.Delete
{
    public class DeletePositionCommandHandler : IRequestHandler<DeletePositionCommand, Result>
    {
        private readonly IRepository<Position> _positionRepository;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeletePositionCommandHandler(
            IRepository<Position> positionRepository,
            IRepository<Employee> employeeRepository,
            IUnitOfWork unitOfWork
        )
        {
            _positionRepository = positionRepository;
            _employeeRepository = employeeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeletePositionCommand request, CancellationToken ct)
        {
            var position = await _positionRepository.FirstOrDefaultAsync(x => x.PositionId == request.PositionId && x.DeletedAt == null);

            if (position == null)
            {
                return Result.Failure("No se encontró el puesto especificado.", ErrorType.NotFound);
            }

            var hasEmployees = await _employeeRepository.AnyAsync(x => x.PositionId == request.PositionId && x.DeletedAt == null);

            if (hasEmployees)
            {
                return Result.Failure("No se puede eliminar el puesto porque tiene empleados asignados.", ErrorType.Conflict);
            }

            position.UpdatedAt = DateTime.UtcNow;
            position.DeletedAt = DateTime.UtcNow;

            await _positionRepository.UpdateAsync(position);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success("Puesto eliminado correctamente.");
        }
    }
}
