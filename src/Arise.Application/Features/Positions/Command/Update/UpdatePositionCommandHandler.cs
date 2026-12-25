using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Positions.Command.Update
{
    public class UpdatePositionCommandHandler : IRequestHandler<UpdatePositionCommand, Result>
    {
        private readonly IRepository<Position> _positionRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePositionCommandHandler(
            IRepository<Position> positionRepository,
            IRepository<Area> areaRepository,
            IUnitOfWork unitOfWork
        )
        {
            _positionRepository = positionRepository;
            _areaRepository = areaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdatePositionCommand request, CancellationToken ct)
        {
            var position = await _positionRepository.FirstOrDefaultAsync(x => x.PositionId == request.PositionId && x.DeletedAt == null);

            if (position == null)
            {
                return Result.Failure("No existe el puesto especificado.", ErrorType.NotFound);
            }

            var existArea = await _areaRepository.AnyAsync(x => x.AreaId == request.AreaId && x.DeletedAt == null);

            if (!existArea)
            {
                return Result.Failure("No existe el área especificada.", ErrorType.NotFound);
            }

            var duplicated = await _positionRepository.AnyAsync(x =>
                x.PositionId != request.PositionId &&
                x.AreaId == request.AreaId &&
                x.DeletedAt == null &&
                x.Name.ToLower() == request.Name.ToLower());

            if (duplicated)
            {
                return Result.Failure("Ya existe un puesto con el mismo nombre en esta área.", ErrorType.Conflict);
            }

            position.AreaId = request.AreaId;
            position.Name = request.Name;
            position.Description = request.Description;
            position.IsLeadership = request.IsLeadership;
            position.UpdatedAt = DateTime.UtcNow;

            await _positionRepository.UpdateAsync(position);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success("Puesto actualizado correctamente.");
        }
    }
}
