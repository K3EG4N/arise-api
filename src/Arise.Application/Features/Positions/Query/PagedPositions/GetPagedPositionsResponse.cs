namespace Arise.Application.Features.Positions.Query.PagedPositions
{
    public class GetPagedPositionsResponse
    {
        public Guid PositionId { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Description { get; set; } 
        public Guid? AreaId { get; set; }
        public string Area { get; set; } = null!;
        public bool IsLeadership { get; set; }
        public int ActiveLeadersCount { get; set; }
    }
}
