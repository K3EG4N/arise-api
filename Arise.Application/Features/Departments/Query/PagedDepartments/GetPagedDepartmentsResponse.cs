namespace Arise.Application.Features.Departments.Query.PagedDepartments
{
    public class GetPagedDepartmentsResponse
    {
        public Guid DepartmentId { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
    }
}
