namespace Arise.Application.Features.Areas.Query.PagedAreas
{
    public class GetPagedAreasResponse
    {
        public Guid AreaId  { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public string Department { get; set; } = null!;
        public Guid DepartmentId { get; set; }
    }
}
