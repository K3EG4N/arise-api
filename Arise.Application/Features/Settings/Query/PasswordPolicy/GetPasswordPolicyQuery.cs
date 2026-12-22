using Arise.Application.Common.Results;
using MediatR;

namespace Arise.Application.Features.Settings.Query.PasswordPolicy
{
    public class GetPasswordPolicyQuery : IRequest<Result<GetPasswordPolicyResponse>> { }
}
