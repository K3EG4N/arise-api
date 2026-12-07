using Arise.Application.Common.Results;
using Arise.Application.Interfaces;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Constants;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Employees.Commands.Create
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Result>
    {
        private readonly IRepository<Employee> _employeeRespository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRepository<Position> _positionRepository;
        private readonly IRepository<Country> _countryRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRepository<UserRole> _userRoleRepository;
        private readonly IRepository<EmployeeStatus> _employeeStatusRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateEmployeeCommandHandler(
            IRepository<Employee> employeeRespository,
            IEmployeeRepository employeeRepository,
            IRepository<Position> positionRepository,
            IRepository<Country> countryRepository,
            IRepository<Role> roleRepository,
            IRepository<Department> departmentRepository,
            IRepository<Area> areaRepository,
            IUserRepository userRepository,
            IRepository<UserRole> userRoleRepository,
            IRepository<EmployeeStatus> employeeStatusRepository,
            IUnitOfWork unitOfWork)
        {
            _employeeRespository = employeeRespository;
            _employeeRepository = employeeRepository;
            _positionRepository = positionRepository;
            _countryRepository = countryRepository;
            _roleRepository = roleRepository;
            _departmentRepository = departmentRepository;
            _areaRepository = areaRepository;
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _employeeStatusRepository = employeeStatusRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var birhthDate = request.BirthDate;

            if (birhthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return Result.Failure("La fecha de nacimiento no puede ser mayor a la fecha actual.");
            }

            if (birhthDate.AddYears(18) > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return Result.Failure("El empleado debe ser mayor de edad.");
            }

            var existDepartment = await _departmentRepository.AnyAsync(d => d.DepartmentId == request.DepartmentId);

            if (!existDepartment)
            {
                return Result.Failure("El departamento no existe.");
            }

            var existArea = await _areaRepository.AnyAsync(a => a.AreaId == request.AreaId);

            if (!existArea)
            {
                return Result.Failure("El área no existe.");
            }

            var existPosition = await _positionRepository.AnyAsync(p => p.PositionId == request.PositionId);

            if (!existPosition)
            {
                return Result.Failure("El puesto no existe.");
            }

            var existCountry = await _countryRepository.AnyAsync(c => c.CountryId == request.CountryId);

            if (!existCountry)
            {
                return Result.Failure("El país no existe.");
            }

            var existPhone = await _employeeRespository.AnyAsync(e => e.Phone == request.Phone);

            if (existPhone)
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
                Password = request.Password,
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

            await _employeeRespository.AddAsync(employee);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success("Empleado registrado correctamente.");
        }
    }
}
