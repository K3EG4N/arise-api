using Arise.Application.Common.Enums;
using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Helpers;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Constants;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Employees.Commands.Create
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Result>
    {
        private const int MaxPhotoSizeInMb = 2;

        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRepository<Position> _positionRepository;
        private readonly IRepository<Country> _countryRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRepository<UserRole> _userRoleRepository;
        private readonly IRepository<EmployeeStatus> _employeeStatusRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public CreateEmployeeCommandHandler(
            IEmployeeRepository employeeRepository,
            IRepository<Position> positionRepository,
            IRepository<Country> countryRepository,
            IRepository<Role> roleRepository,
            IRepository<Department> departmentRepository,
            IRepository<Area> areaRepository,
            IUserRepository userRepository,
            IRepository<UserRole> userRoleRepository,
            IRepository<EmployeeStatus> employeeStatusRepository,
            IFileStorageService fileStorageService,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _employeeRepository = employeeRepository;
            _positionRepository = positionRepository;
            _countryRepository = countryRepository;
            _roleRepository = roleRepository;
            _departmentRepository = departmentRepository;
            _areaRepository = areaRepository;
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _employeeStatusRepository = employeeStatusRepository;
            _fileStorageService = fileStorageService;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            if (request.Photo != null)
            {
                var photoError = FileHelper.ValidateSize(request.Photo, MaxPhotoSizeInMb);

                if (photoError != null)
                {
                    return Result.Failure(photoError, ErrorType.Validation);
                }
            }

            var birhthDate = request.BirthDate;

            if (birhthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return Result.Failure("La fecha de nacimiento no puede ser mayor a la fecha actual.");
            }

            if (birhthDate.AddYears(18) > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return Result.Failure("El empleado debe ser mayor de edad.");
            }

            var existDni = await _employeeRepository.AnyAsync(e => e.Dni == request.Dni && e.DeletedAt == null);

            if (existDni)
            {
                return Result.Failure("El dni ya se encuentra registrado.", ErrorType.Conflict);
            }

            var existDepartment = await _departmentRepository.AnyAsync(d => d.DepartmentId == request.DepartmentId && d.DeletedAt == null);

            if (!existDepartment)
            {
                return Result.Failure("El departamento no existe.");
            }

            var existArea = await _areaRepository.AnyAsync(a => a.AreaId == request.AreaId && a.DeletedAt == null);

            if (!existArea)
            {
                return Result.Failure("El área no existe.");
            }

            var existPosition = await _positionRepository.AnyAsync(p => p.PositionId == request.PositionId && p.DeletedAt == null);

            if (!existPosition)
            {
                return Result.Failure("El puesto no existe.");
            }

            var existCountry = await _countryRepository.AnyAsync(c => c.CountryId == request.CountryId && c.DeletedAt == null);

            if (!existCountry)
            {
                return Result.Failure("El país no existe.");
            }

            var existPhone = await _employeeRepository.AnyAsync(e => e.Phone == request.Phone);

            if (existPhone && request.Phone != null)
            {
                return Result.Failure("El número de teléfono ya está en uso.");
            }

            if (request.TerminationDate != null)
            {
                if (request.TerminationDate <= request.HireDate)
                {
                    return Result.Failure("La fecha de finalización no puede ser menor o igual a la fecha de contratación.");
                }
            }

            var existEmail = await _userRepository.AnyAsync(u => u.Email.ToLower() == request.Email.ToLower());

            if (existEmail)
            {
                return Result.Failure("El correo electrónico ya está en uso.");
            }

            var existRole = await _roleRepository.AnyAsync(r => r.RoleId == request.RoleId);

            if (!existRole)
            {
                return Result.Failure("El rol no existe.");
            }

            var adminRole = await _roleRepository.FirstOrDefaultAsync(r => r.Code == ROLE_CODES.ADMIN);

            if (adminRole != null)
            {
                if (request.RoleId == adminRole.RoleId)
                {
                    return Result.Failure("No se puede asignar el rol de administrador a un empleado.");
                }
            }

            var successStatus = await _employeeStatusRepository.FirstOrDefaultAsync(s => s.Code == EMPLOYEE_STATUS_CODE.ACTIVE);

            if (successStatus == null)
            {
                return Result.Failure("No se pudo encontrar el estado de empleado activo.");
            }

            var user = new User
            {
                Email = request.Email,
                Password = _passwordHasher.Hash(request.Password),
                Username = await _userRepository.GenerateUsernameAsync(request.FirstName, request.PaternalLastName, cancellationToken)
            };

            await _userRepository.AddAsync(user);

            var userRole = new UserRole
            {
                RoleId = request.RoleId,
                UserId = user.UserId
            };

            await _userRoleRepository.AddAsync(userRole);

            var employee = new Employee
            {
                EmployeeId = Guid.NewGuid(),
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                PaternalLastName = request.PaternalLastName,
                MaternalLastName = request.MaternalLastName,
                Dni = request.Dni,
                BirthDate = request.BirthDate,
                Phone = request.Phone,
                HireDate = request.HireDate,
                TerminationDate = request.TerminationDate,
                PositionId = request.PositionId,
                CountryId = request.CountryId,
                UserId = user.UserId,
                Gender = request.Gender,
                Code = await _employeeRepository.GenerateNextCodeAsync(cancellationToken),
                StatusId = successStatus.EmployeeStatusId,
            };

            if (request.Photo != null)
            {
                employee.Photo = await SavePhotoAsync(request.Photo, employee.EmployeeId, cancellationToken);
            }

            await _employeeRepository.AddAsync(employee);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                if (employee.Photo != null)
                {
                    await _fileStorageService.DeleteAsync(employee.Photo, CancellationToken.None);
                }

                throw;
            }

            return Result.Success("Empleado registrado correctamente.");
        }

        private Task<string> SavePhotoAsync(FileUpload photo, Guid employeeId, CancellationToken cancellationToken)
        {
            return _fileStorageService.UploadAsync(photo.Content, photo.FileName, photo.ContentType, "employees", employeeId.ToString(), cancellationToken);
        }
    }
}
