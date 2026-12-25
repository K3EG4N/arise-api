using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Application.Resources;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Areas.Command.Delete
{
    public class DeleteAreaCommandHandler : IRequestHandler<DeleteAreaCommand, Result>
    {
        private readonly IRepository<Area> _areaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAreaCommandHandler(
            IRepository<Area> areaRepository,
            IUnitOfWork unitOfWork
        )
        {
            _areaRepository = areaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteAreaCommand request, CancellationToken ct)
        {
            var area = await _areaRepository.FirstOrDefaultAsync(x => x.AreaId == request.AreaId && x.DeletedAt == null);

            if (area == null)
            {
                return Result.Failure(Messages.Area_NotFound, ErrorType.NotFound);
            }

            area.UpdatedAt = DateTime.UtcNow;
            area.DeletedAt = DateTime.UtcNow;

            await _areaRepository.UpdateAsync(area);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(Messages.Area_Deleted);
        }
    }
}
