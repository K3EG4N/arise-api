using Arise.Application.Common.Enums;
using Arise.Application.Common.Results;
using Arise.Application.Helpers;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Application.Templates;
using Arise.Domain.Constants;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Employees.ProcessImport
{
    public class ProcessEmployeeImportCommandHandler : IRequestHandler<ProcessEmployeeImportCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<ImportJob> _importJobRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRepository<Position> _positionRepository;
        private readonly IRepository<Country> _countryRepository;
        private readonly IRepository<EmployeeStatus> _employeeStatusRepository;
        private readonly IExcelService _excelService;
        private readonly IFileStorageService _storageService;

        public ProcessEmployeeImportCommandHandler(
            IUnitOfWork unitOfWork,
            IRepository<ImportJob> importJobRepository,
            IEmployeeRepository employeeRepository,
            IRepository<Position> positionRepository,
            IRepository<Country> countryRepository,
            IRepository<EmployeeStatus> employeeStatusRepository,
            IExcelService excelService,
            IFileStorageService storageService
        )
        {
            _unitOfWork = unitOfWork;
            _importJobRepository = importJobRepository;
            _employeeRepository = employeeRepository;
            _positionRepository = positionRepository;
            _excelService = excelService;
            _storageService = storageService;
            _countryRepository = countryRepository;
            _employeeStatusRepository = employeeStatusRepository;
        }

        public async Task<Result> Handle(ProcessEmployeeImportCommand request, CancellationToken ct)
        {
            var job = await _importJobRepository.FirstOrDefaultAsync(x => 
                x.DeletedAt == null &&
                x.ImportJobId == request.ImportJobId
                //x.Status == ImportStatus.Pending
            );

            if (job is null)
                return Result.Failure("La importación no existe.", ErrorType.NotFound);

            if (job.FinishedAt is not null)
                return Result.Success("La importación ya fue procesada.");

            job.Status = ImportStatus.Processing;
            await _unitOfWork.SaveChangesAsync(ct);

            await using var file = await _storageService.DownloadASync(job.BlobPath, ct);

            if (file is null)
            {
                job.Status = ImportStatus.Failed;
                job.Message = "No se encontró el archivo.";
                job.FinishedAt = DateTime.UtcNow;
               
                await _unitOfWork.SaveChangesAsync(ct);

                return Result.Failure(job.Message, ErrorType.NotFound);
            }

            var activeStatus = await _employeeStatusRepository.FirstOrDefaultAsync(x => x.Code == EMPLOYEE_STATUS_CODE.ACTIVE);

            if (activeStatus is null)
            {
                job.Status = ImportStatus.Failed;
                job.Message = "No se pudo encontrar el estado de empleado activo.";
                job.FinishedAt = DateTime.UtcNow;

                await _unitOfWork.SaveChangesAsync(ct);

                return Result.Failure(job.Message, ErrorType.NotFound);
            }

            using var memory = new MemoryStream();
            await file.CopyToAsync(memory, ct);
            memory.Position = 0;

            var rows = _excelService.Read(memory);

            var processedDnis = new HashSet<string>();
            var processedPhones = new HashSet<string>();
            string? lastCode = null;
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            foreach (var row in rows)
            {
                var dni = row.Values[EmployeeImportTemplate.Dni].Trim();
                var gender = row.Values[EmployeeImportTemplate.Gender].Trim();
                var firstName = row.Values[EmployeeImportTemplate.FirstName].Trim();
                var middleName = row.Values[EmployeeImportTemplate.MiddleName].Trim();
                var paternalLastname = row.Values[EmployeeImportTemplate.PaternalLastName].Trim();
                var maternalLastname = row.Values[EmployeeImportTemplate.MaternalLastName].Trim();
                var position = row.Values[EmployeeImportTemplate.Position].Trim();
                var nationality = row.Values[EmployeeImportTemplate.Nationality].Trim();
                var phone = row.Values[EmployeeImportTemplate.Phone].Trim();
                var supervisor = row.Values[EmployeeImportTemplate.Supervisor].Trim();

                var errors = ImportHelper.ValidateRequired(row, EmployeeImportTemplate.RequiredColumns);

                var birthdate = ImportHelper.ParseDate(row, EmployeeImportTemplate.BirthDate, errors);
                var startDate = ImportHelper.ParseDate(row, EmployeeImportTemplate.StartDate, errors);
                var endDate = ImportHelper.ParseDate(row, EmployeeImportTemplate.EndDate, errors);

                if (birthdate > today)
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.BirthDate,
                        Message = "La fecha de nacimiento no puede ser mayor a la fecha actual."
                    });
                }
                else if (birthdate?.AddYears(18) > today)
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.BirthDate,
                        Message = "El empleado debe ser mayor de edad."
                    });
                }

                if (startDate > endDate)
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.EndDate,
                        Message = "La fecha de inicio no puede ser mayor a la fecha fin."
                    });
                }

                if (!string.IsNullOrEmpty(dni) && (dni.Length != 8 || !dni.All(char.IsAsciiDigit)))
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.Dni,
                        Message = $"El DNI '{dni}' debe tener 8 dígitos."
                    });
                }

                if (!string.IsNullOrEmpty(dni) && !processedDnis.Add(dni))
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.Dni,
                        Message = $"El DNI '{dni}' está repetido en el archivo."
                    });
                }

                var currentPosition = await _positionRepository.FirstOrDefaultAsync(x => x.Code == position.Split('-')[0].Trim() && x.DeletedAt == null);

                if (!string.IsNullOrEmpty(position) && currentPosition is null)
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.Position,
                        Message = $"No existe el puesto indicado."
                    });
                }

                var country = await _countryRepository.FirstOrDefaultAsync(x => x.Name.ToLower() == nationality.ToLower() && x.DeletedAt == null);

                if (!string.IsNullOrEmpty(nationality) && country is null)
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.Nationality,
                        Message = $"No existe el pais de nacionalidad indicado."
                    });
                }

                if (!string.IsNullOrEmpty(supervisor))
                {
                    if (supervisor.Length != 8 || !supervisor.All(char.IsAsciiDigit))
                    {
                        errors.Add(new ImportJobError
                        {
                            RowNumber = row.Index,
                            ColumnName = EmployeeImportTemplate.Supervisor,
                            Message = $"El DNI del supervisor '{supervisor}' debe tener 8 dígitos."
                        });
                    }
                }

                var parsedGender = ParseGender(gender);

                if (!string.IsNullOrWhiteSpace(gender) && parsedGender is null)
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.Gender,
                        Message = $"El género '{gender}' no es válido."
                    });
                }

                if (!string.IsNullOrEmpty(phone))
                {
                    var existPhone = await _employeeRepository.AnyAsync(x => x.Phone == phone && x.Dni != dni);

                    if (existPhone || !processedPhones.Add(phone))
                    {
                        errors.Add(new ImportJobError
                        {
                            RowNumber = row.Index,
                            ColumnName = EmployeeImportTemplate.Phone,
                            Message = $"El nümero de teléfono ya está registrado."
                        });
                    }
                }

                var employee = await _employeeRepository.FirstOrDefaultAsync(
                    predicate: x => x.Dni == dni && x.DeletedAt == null,
                    includes: x => x.Status
                );

                if (employee?.Status.Code == EMPLOYEE_STATUS_CODE.INACTIVE)
                {
                    errors.Add(new ImportJobError
                    {
                        RowNumber = row.Index,
                        ColumnName = EmployeeImportTemplate.Dni,
                        Message = $"El empleado con DNI '{dni}' está inactivo y no se puede actualizar."
                    });
                }

                if (errors.Count > 0)
                {
                    foreach (var error in errors)
                        job.Errors.Add(error);

                    continue;
                }

                // CREATE
                if (employee is null)
                {
                    lastCode = lastCode is null
                        ? await _employeeRepository.GenerateNextCodeAsync(ct)
                        : IncrementCode(lastCode);

                    await _employeeRepository.AddAsync(new Employee
                    {
                        EmployeeId = Guid.NewGuid(),
                        Code = lastCode,
                        Dni = dni,
                        FirstName = firstName,
                        MiddleName = StringHelper.NullIfEmpty(middleName),
                        PaternalLastName = paternalLastname,
                        MaternalLastName = StringHelper.NullIfEmpty(maternalLastname),
                        Gender = parsedGender!.Value,
                        BirthDate = birthdate!.Value,
                        HireDate = startDate!.Value,
                        TerminationDate = endDate,
                        Phone = StringHelper.NullIfEmpty(phone),
                        PositionId = currentPosition!.PositionId,
                        CountryId = country!.CountryId,
                        StatusId = activeStatus.EmployeeStatusId
                    });
                }
                // UPDATE
                else
                {
                    employee.FirstName = firstName;
                    employee.MiddleName = StringHelper.NullIfEmpty(middleName) ?? employee.MiddleName;
                    employee.PaternalLastName = paternalLastname;
                    employee.MaternalLastName = StringHelper.NullIfEmpty(maternalLastname) ?? employee.MaternalLastName;
                    employee.PositionId = currentPosition!.PositionId;
                    employee.CountryId = country!.CountryId;
                    employee.BirthDate = birthdate!.Value;
                    employee.HireDate = startDate!.Value;
                    employee.Phone = StringHelper.NullIfEmpty(phone) ?? employee.Phone;
                    employee.Gender = parsedGender!.Value;

                    if (endDate is not null || employee.TerminationDate < startDate)
                        employee.TerminationDate = endDate;
                }
            }

            job.Status = ImportStatus.Completed;
            job.FinishedAt = DateTime.UtcNow;
            job.FailedRows = job.Errors.Select(x => x.RowNumber).Distinct().Count();
            job.SucceededRows = rows.Count - job.FailedRows;

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success("Correcto.");
        }


        private static string IncrementCode(string code)
        {
            const string prefix = "EMP";
            return $"{prefix}{int.Parse(code[prefix.Length..]) + 1:D3}";
        }

        public static Gender? ParseGender(string text) => text.Trim().ToUpperInvariant() switch
        {
            "MASCULINO" => Gender.Male,
            "FEMENINO" => Gender.Female,
            "OTRO" => Gender.Other,
            _ => null
        };
    }
}
