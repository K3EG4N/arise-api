using Arise.Application.Common.Models;
using Arise.Application.Common.Results;
using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using MediatR;

namespace Arise.Application.Features.Roles.Query
{
    public class GetRoleOptionsQueryHandler : IRequestHandler<GetRoleOptionsQuery, Result<List<SelectOptions>>>
    {
        private readonly IRepository<Role> _roleRepository;

        public GetRoleOptionsQueryHandler(IRepository<Role> roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Result<List<SelectOptions>>> Handle(GetRoleOptionsQuery request, CancellationToken cancellationToken)
        {
            var roles = await _roleRepository.GetAllAsync(x => x.DeletedAt == null, orderBy: x => x.OrderBy(x => x.Name));

            return Result<List<SelectOptions>>.Success(
                    [.. roles.Select(x => new SelectOptions() 
                        { 
                            Key = x.RoleId, 
                            Name = x.Name,
                            Description = x.Description
                        }
                    )]);
        }
    }
}
