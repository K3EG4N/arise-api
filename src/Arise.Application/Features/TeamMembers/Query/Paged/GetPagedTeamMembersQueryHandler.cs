using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Application.Interfaces.Services;
using Arise.Domain.Entities;
using MediatR;
using System.Linq.Expressions;

namespace Arise.Application.Features.TeamMembers.Query.Paged
{
    public class GetPagedTeamMembersQueryHandler : IRequestHandler<GetPagedTeamMembersQuery ,Result<PagedResult<GetPagedTeamMembersResponse>>>
    {
        private readonly IRepository<TeamMember> _teamMemberRepository;
        private readonly IFileStorageService _fileStorageService;

        public GetPagedTeamMembersQueryHandler(
            IRepository<TeamMember> teamMemberRepository,
            IFileStorageService fileStorageService
        )
        {
            _teamMemberRepository = teamMemberRepository;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<PagedResult<GetPagedTeamMembersResponse>>> Handle(GetPagedTeamMembersQuery request, CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow.Date;

            Expression<Func<TeamMember, bool>> predicate = x => x.DeletedAt == null
                && x.TeamId == request.TeamId
                && (request.Search == null || x.Employee.FirstName.Contains(request.Search) || x.Employee.PaternalLastName.Contains(request.Search) || x.Employee.MaternalLastName.Contains(request.Search) || x.Employee.Dni.Contains(request.Search) || x.Employee.Code.Contains(request.Search))
            //&& x.ValidFrom <= DateOnly.FromDateTime(today) && (x.ValidTo == null || x.ValidTo >= DateOnly.FromDateTime(today));
            ;

            var teamMembers = await _teamMemberRepository.GetAllAsync(
                predicate,
                skip: request.Page,
                take: request.PageSize,
                includes: tm => tm.Employee.Position
            );

            var total = await _teamMemberRepository.CountAsync(predicate);

            var items = teamMembers.Select(tm => new GetPagedTeamMembersResponse
            {
                TeamMemberId = tm.TeamMemberId,
                Name = $"{tm.Employee.FirstName} {tm.Employee.PaternalLastName} {tm.Employee.MaternalLastName}",
                Dni = tm.Employee.Dni,
                Code = tm.Employee.Code,
                Position = tm.Employee.Position.Name,
                Photo = _fileStorageService.GetUrl(tm.Employee.Photo),
                StartDate = tm.ValidFrom.ToString("yyyy-MM-dd"),
                EndDate = tm.ValidTo?.ToString("yyyy-MM-dd") ?? ""
            }).ToList();

            return Result<PagedResult<GetPagedTeamMembersResponse>>.Success(PagedResult<GetPagedTeamMembersResponse>.FromSkipTake(
                items,
                total,
                request.Page,
                request.PageSize
            ));
        }
    }
}
