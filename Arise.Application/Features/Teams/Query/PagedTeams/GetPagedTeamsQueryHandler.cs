using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Helpers;
using Arise.Application.Interfaces;
using Arise.Application.Interfaces.Repository;
using MediatR;
using System.Text.Json;

namespace Arise.Application.Features.Teams.Query.PagedTeams
{
    public class GetPagedTeamsQueryHandler : IRequestHandler<GetPagedTeamsQuery, Result<PagedResult<GetPagedTeamsResponse>>>
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IFileStorageService _fileStorageService;

        public GetPagedTeamsQueryHandler(
            ITeamRepository teamRepository,
            IFileStorageService fileStorageService)
        {
            _teamRepository = teamRepository;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<PagedResult<GetPagedTeamsResponse>>> Handle(GetPagedTeamsQuery request,CancellationToken ct)
        {
            var teams = await _teamRepository.GetPagedAsync(
                request.Page,
                request.PageSize,
                ct);

            var items = teams.Items
                .Select(team => new GetPagedTeamsResponse
                {
                    TeamId = team.TeamId,
                    Name = team.Name,
                    TeamLeaderId = team.Leader?.EmployeeId ?? Guid.Empty,
                    LeaderName = team.Leader?.Name,
                    ValidFrom = team.Leader == null ? "" : DateHelper.ToDayMonthYear(team.Leader.ValidFrom),
                    ValidTo = team.Leader == null || team.Leader?.ValidTo == null ? "" : DateHelper.ToDayMonthYear(team.Leader.ValidTo.Value),
                    Members = team.Members
                        .Select(member => new TeamMembersDTO
                        {
                            MemberId = member.EmployeeId,
                            Name = member.Name,
                            Photo = _fileStorageService.GetUrl(member.Photo)
                        })
                        .ToList()
                })
                .ToList();

            var result = PagedResult<GetPagedTeamsResponse>.FromSkipTake(
                items,
                teams.Total,
                request.Page,
                request.PageSize);

            return Result<PagedResult<GetPagedTeamsResponse>>.Success(result);
        }
    }
}
