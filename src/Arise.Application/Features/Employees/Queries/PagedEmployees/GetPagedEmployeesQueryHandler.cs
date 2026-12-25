using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Helpers;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;
using System.Linq.Expressions;

namespace Arise.Application.Features.Employees.Queries.PagedEmployees
{
    public class GetPagedEmployeesQueryHandler : IRequestHandler<GetPagedEmployeesQuery, Result<PagedResult<GetPagedEmployeesResponse>>>
    {
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IFileStorageService _fileStorageService;

        public GetPagedEmployeesQueryHandler(IRepository<Employee> employeeRepository, IFileStorageService fileStorageService)
        {
            _employeeRepository = employeeRepository;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<PagedResult<GetPagedEmployeesResponse>>> Handle(GetPagedEmployeesQuery request, CancellationToken cancellationToken)
        {   
            Expression<Func<Employee, bool>> query = x => x.DeletedAt == null &&
                (request.Genders == null || request.Genders.Contains(x.Gender)) &&
                (request.DepartmentId == null || (x.Position != null && request.DepartmentId.Contains(x.Position.Area.DepartmentId))) &&
                (request.AreaId == null || (x.Position != null && request.AreaId.Contains(x.Position.AreaId))) &&
                (request.PositionId == null || (x.PositionId != null && request.PositionId.Contains(x.PositionId.Value))) &&
                (request.Status == null || request.Status.Contains(x.Status.Code)) &&
                ((request.BirthDateFrom == null || x.BirthDate >= request.BirthDateFrom) && (request.BirthDateTo == null || x.BirthDate <= request.BirthDateTo)) &&
                (string.IsNullOrEmpty(request.Search) || x.Code.ToLower().Contains(request.Search.ToLower()) || x.Dni.ToLower().Contains(request.Search.ToLower()) ||
                (x.FirstName + (x.MiddleName != null && x.MiddleName != "" ? " " + x.MiddleName : "") + " " +  x.PaternalLastName +
                (x.MaternalLastName != null && x.MaternalLastName != "" ? " " + x.MaternalLastName : ""))
                .ToLower().Contains(request.Search.ToLower()));

            var employees = await _employeeRepository.GetAllAsync(query, 
                orderBy: x => x.OrderBy(x => x.BirthDate),
                skip: request.Page,
                take: request.PageSize,
                includes:
                [
                    x => x.Position.Area.Department,
                    x => x.User!,
                    x => x.Country,
                    x => x.Status
                ]);

            var total = await _employeeRepository.CountAsync(query);

            var items = employees.Select(e => new GetPagedEmployeesResponse()
            {
                Id = e.EmployeeId,
                Name = StringHelper.JoinNonEmpty([e.FirstName, e.MiddleName, e.PaternalLastName, e.MaternalLastName]),
                Dni = e.Dni,
                Code = e.Code,
                Photo = _fileStorageService.GetUrl(e.Photo),
                Position = e.Position.Name,
                Area = e.Position.Area.Name,
                Department = e.Position.Area.Department.Name,
                BirthDate = DateHelper.ToDayMonthYear(e.BirthDate),
                Gender = e.Gender,
                Phone = e.Phone,
                HireDate = DateHelper.ToDayMonthYear(e.HireDate),
                TerminationDate = e.TerminationDate == null ? null : DateHelper.ToDayMonthYear(e.TerminationDate ?? DateOnly.MinValue),
                Status = e.Status.Name,
                StatusCode = e.Status.Code,
                Email = e.User?.Email,
                Country = e.Country.Name,
                Username = e.User?.Username
            }).ToList();

            return Result<PagedResult<GetPagedEmployeesResponse>>.Success(PagedResult<GetPagedEmployeesResponse>.FromSkipTake(
                items,
                total,
                request.Page,
                request.PageSize
            ));
        }
    }
}
