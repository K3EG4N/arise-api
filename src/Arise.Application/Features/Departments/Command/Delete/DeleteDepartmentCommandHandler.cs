using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Departments.Command.Delete
{
    public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Result>
    {
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDepartmentCommandHandler(
            IRepository<Department> departmentRepository,
            IRepository<Area> areaRepository,
            IUnitOfWork unitOfWork
        )
        {
            _departmentRepository = departmentRepository;
            _areaRepository = areaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteDepartmentCommand request, CancellationToken ct)
        {
            var department = await _departmentRepository.FirstOrDefaultAsync(x => x.DepartmentId == request.DepartmentId && x.DeletedAt == null);

            if (department == null)
            {
                return Result.Failure("No se encontró el departamento especificado.", ErrorType.NotFound);
            }

            var hasAreas = await _areaRepository.AnyAsync(x => x.DepartmentId == request.DepartmentId && x.DeletedAt == null);

            if (hasAreas)
            {
                return Result.Failure("No se puede eliminar el departamento porque tiene áreas asignadas.", ErrorType.Conflict);
            }

            department.UpdatedAt = DateTime.UtcNow;
            department.DeletedAt = DateTime.UtcNow;

            await _departmentRepository.UpdateAsync(department);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success("Departamento eliminado correctamente.");
        }
    }
}
