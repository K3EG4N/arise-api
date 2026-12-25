using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Application.Resources;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Areas.Command.Update
{
    public class UpdateAreaCommandHandler : IRequestHandler<UpdateAreaCommand, Result>
    {
        private readonly IRepository<Area> _areaRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAreaCommandHandler(
            IRepository<Area> areaRepository,
            IRepository<Department> departmentRepository,
            IUnitOfWork unitOfWork
        )
        {
            _areaRepository = areaRepository;
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateAreaCommand request, CancellationToken ct)
        {
            var area = await _areaRepository.FirstOrDefaultAsync(x => x.AreaId == request.AreaId && x.DeletedAt == null);

            if (area == null)
            {
                return Result.Failure(Messages.Area_NotFound, ErrorType.NotFound);
            }

            var department = await _departmentRepository.AnyAsync(x => x.DepartmentId == request.DepartmentId);

            if (!department)
            {
                return Result.Failure(Messages.Department_NotFound, ErrorType.NotFound);
            }

            area.DepartmentId = request.DepartmentId;
            area.Name = request.Name;
            area.Description = request.Description;
            area.UpdatedAt = DateTime.UtcNow;

            await _areaRepository.UpdateAsync(area);

            await _unitOfWork.SaveChangesAsync();

            return Result.Success(Messages.Area_Updated);
        }
    }
}
