namespace Arise.Application.Features.Users.Query.Paged
{
    public class GetPagedUsersResponse
    {
        public string Email { get; set; } = null!;
        public string? Username { get; set; } = null!;
        public string? EmployeeCode { get; set; }
    }
}
