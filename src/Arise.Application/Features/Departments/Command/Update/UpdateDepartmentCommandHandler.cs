using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Departments.Command.Update
{
    public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Result>
    {
        private readonly IRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDepartmentCommandHandler(
            IRepository<Department> departmentRepository,
            IUnitOfWork unitOfWork
        )
        {
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateDepartmentCommand request, CancellationToken ct)
        {
            var department = await _departmentRepository.FirstOrDefaultAsync(x => x.DepartmentId == request.DepartmentId && x.DeletedAt == null);

            if (department == null)
            {
                return Result.Failure("No existe el departamento especificado.", ErrorType.NotFound);
            }

            var duplicated = await _departmentRepository.AnyAsync(x =>
                x.DepartmentId != request.DepartmentId &&
                x.DeletedAt == null &&
                x.Name.ToLower() == request.Name.ToLower());

            if (duplicated)
            {
                return Result.Failure("Ya existe un departamento con el mismo nombre.", ErrorType.Conflict);
            }

            department.Name = request.Name;
            department.Description = request.Description;
            department.UpdatedAt = DateTime.UtcNow;

            await _departmentRepository.UpdateAsync(department);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success("Departamento actualizado correctamente.");
        }
    }
}
