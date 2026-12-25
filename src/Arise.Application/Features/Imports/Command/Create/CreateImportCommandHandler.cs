using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Helpers;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Imports.Command.Create
{
    public class CreateImportCommandHandler : IRequestHandler<CreateImportCommand ,Result>
    {
        private readonly IExcelService _excelService;
        private readonly IFileStorageService _fileStorageService;
        private readonly ICurrentUserService _userService;
        private readonly IQueueService _queueService;
        private readonly IRepository<ImportJob> _importJobRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateImportCommandHandler(
            IExcelService excelService,
            IFileStorageService fileStorageService,
            ICurrentUserService tokenService,
            IQueueService queueService,
            IRepository<ImportJob> importJobRepository,
            IUnitOfWork unitOfWork
        )
        {
            _excelService = excelService;
            _fileStorageService = fileStorageService;
            _userService = tokenService;
            _queueService = queueService;
            _importJobRepository = importJobRepository;
            _unitOfWork = unitOfWork;
        }
        
        public async Task<Result> Handle(CreateImportCommand request, CancellationToken ct)
        {
            var definition = request.Type is { } type ? ImportDefinitions.Find(type) : null;

            if (definition is null)
                return Result<Guid>.Failure("El tipo de importación no es válido.", ErrorType.Validation);

            var sizeError = FileHelper.ValidateSize(request.File, 5);

            if (sizeError != null)
                return Result.Failure(sizeError, ErrorType.Validation);

            //var headers = _excelService.ReadHeaders(request.File.Content);

            //var validateHeadersMessage = EmployeeImportTemplate.ValidateHeaders(headers);

            //if (!string.IsNullOrEmpty(validateHeadersMessage))
            //    return Result.Failure(validateHeadersMessage, ErrorType.Validation);

            var totalRows = _excelService.CountRows(request.File.Content) - 1;

            if (totalRows == 0)
                return Result.Failure("El archivo no contiene empleados.", ErrorType.Validation);

            var jobId = Guid.NewGuid();

            var path = await _fileStorageService.UploadAsync(
                request.File.Content,
                request.File.FileName,
                request.File.ContentType,
                definition.Folder,
                jobId.ToString(),
                ct
            );

            var job = new ImportJob
            {
                ImportJobId = jobId,
                BlobPath = path,
                FileName = request.File.FileName,
                RequestedBy = _userService.UserId!.Value,
                Type = ImportType.Employees,
                Status = ImportStatus.Pending,
                TotalRows = totalRows
            };

            await _importJobRepository.AddAsync(job);
            await _unitOfWork.SaveChangesAsync(ct);

            try
            {
                await _queueService.SendAsync(definition.Queue, job.ImportJobId.ToString(), ct);
            }
            catch
            {
                job.Status = ImportStatus.Failed;
                job.Message = "No se pudo enviar el archivo a procesar.";
                job.FinishedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);

                return Result.Failure(job.Message, ErrorType.Failure);
            }

            return Result.Success("Archivo subido correctamente.");
        }
    }
}
