using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;
using System.Linq.Expressions;

namespace Arise.Application.Features.Users.Query.Paged
{
    public class GetPagedUsersQueryHandler : IRequestHandler<GetPagedUsersQuery, Result<PagedResult<GetPagedUsersResponse>>>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Employee> _employeeRepository;

        public GetPagedUsersQueryHandler(
            IRepository<User> userRepository,
            IRepository<Employee> employeeRepository
        )
        {
            _userRepository = userRepository;
            _employeeRepository = employeeRepository;   
        }

        public async Task<Result<PagedResult<GetPagedUsersResponse>>> Handle(GetPagedUsersQuery request, CancellationToken cancellationToken)
        {
            var employees = await _employeeRepository.GetAllAsync(
                predicate: e => e.DeletedAt == null && e.UserId != null
            );

            var userIdsWithEmployee = employees.Select(e => e.UserId!.Value).Distinct().ToList();

            Expression<Func<User, bool>> predicate = request.HasEmployee switch
            {
                true => u => (request.Search == null || (u.Username != null && u.Username.Contains(request.Search)) || u.Email.Contains(request.Search)) && 
                             u.DeletedAt == null && userIdsWithEmployee.Contains(u.UserId),
                false => u => (request.Search == null || (u.Username != null && u.Username.Contains(request.Search)) || u.Email.Contains(request.Search)) && 
                              u.DeletedAt == null && !userIdsWithEmployee.Contains(u.UserId),
                null => u => (request.Search == null || (u.Username != null && u.Username.Contains(request.Search)) || u.Email.Contains(request.Search)) && 
                             u.DeletedAt == null
            };

            var users = await _userRepository.GetAllAsync(
                    predicate: predicate,
                    //orderBy: q => q.OrderBy(u => u.CreatedAt),
                    skip: request.Page,
                    take: request.PageSize
                );

            var total = await _userRepository.CountAsync(predicate);

            var items = from u in users
                        join e in employees on u.UserId equals e.UserId into ue
                        from e in ue.DefaultIfEmpty()
                        select new GetPagedUsersResponse
                        {
                            Email = u.Email,
                            Username = u.Username,
                            EmployeeCode = e?.Code
                        };

            return Result<PagedResult<GetPagedUsersResponse>>.Success(PagedResult<GetPagedUsersResponse>.FromSkipTake(
                [.. items],
                total,
                request.Page,
                request.PageSize
            ));
        }
    }
}
