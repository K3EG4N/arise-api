using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Departments.Command.Create
{
    public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateDepartmentCommandHandler(
            IDepartmentRepository departmentRepository,
            IUnitOfWork unitOfWork)
        {
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CreateDepartmentCommand request, CancellationToken ct)
        {
            var existDepartment = await _departmentRepository.AnyAsync(x =>
                x.DeletedAt == null &&
                x.Name.ToLower() == request.Name.ToLower());

            if (existDepartment)
            {
                return Result.Failure("Ya existe un departamento con el mismo nombre.", ErrorType.Conflict);
            }

            var newCode = await _departmentRepository.GenerateNextCodeAsync();

            var newDepartment = new Department()
            {
                Name = request.Name,
                Description = request.Description,
                Code = newCode,
            };

            await _departmentRepository.AddAsync(newDepartment);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success("Departamento creado correctamente.");
        }
    }
}
