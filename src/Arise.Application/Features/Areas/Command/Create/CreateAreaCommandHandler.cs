using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Application.Resources;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Areas.Command.Create
{
    public class CreateAreaCommandHandler : IRequestHandler<CreateAreaCommand, Result>
    {
        private readonly IAreaRepository _areaRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateAreaCommandHandler(
            IAreaRepository areaRepository,
            IRepository<Department> departmentRepository,
            IUnitOfWork unitOfWork)
        {
            _areaRepository = areaRepository;
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CreateAreaCommand request, CancellationToken ct)
        {
            var existArea = await _areaRepository.AnyAsync(x => x.Name.ToLower() == request.Name.ToLower());

            if (existArea)
            {
                return Result.Failure(string.Format(Messages.Area_AlreadyExists, request.Name), ErrorType.Conflict);
            }

            var existDepartment = await _departmentRepository.AnyAsync(x => x.DepartmentId == request.DepartmentId);

            if (!existDepartment) 
            {
                return Result.Failure(Messages.Department_NotFound, ErrorType.NotFound);
            }

            var newCode = await _areaRepository.GenerateNextCodeAsync();

            var newArea = new Area()
            {
                Name = request.Name,
                Description = request.Description,
                Code = newCode,
                DepartmentId = request.DepartmentId,
            };

            await _areaRepository.AddAsync(newArea);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(Messages.Area_Created);
        }
    }
}
