using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Positions.Command.Create
{
    public class CreatePositionCommandHandler : IRequestHandler<CreatePositionCommand, Result>
    {
        private readonly IPositionRepository _positionRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePositionCommandHandler(
            IPositionRepository positionRepository,
            IRepository<Area> areaRepository,
            IUnitOfWork unitOfWork)
        {
            _positionRepository = positionRepository;
            _areaRepository = areaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CreatePositionCommand request, CancellationToken ct)
        {
            var existArea = await _areaRepository.AnyAsync(x => x.AreaId == request.AreaId && x.DeletedAt == null);

            if (!existArea)
            {
                return Result.Failure("No existe el área especificada.", ErrorType.NotFound);
            }

            var existPosition = await _positionRepository.AnyAsync(x =>
                x.AreaId == request.AreaId &&
                x.DeletedAt == null &&
                x.Name.ToLower() == request.Name.ToLower());

            if (existPosition)
            {
                return Result.Failure("Ya existe un puesto con el mismo nombre en esta área.", ErrorType.Conflict);
            }

            var newCode = await _positionRepository.GenerateNextCodeAsync();

            var newPosition = new Position()
            {
                Name = request.Name,
                Description = request.Description,
                Code = newCode,
                AreaId = request.AreaId,
                IsLeadership = request.IsLeadership,
            };

            await _positionRepository.AddAsync(newPosition);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success("Puesto creado correctamente.");
        }
    }
}
