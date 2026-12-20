namespace Arise.Application.Features.Employees.Queries.Statistics
{
    public class GetEmployeeStatisticsResponse
    {
        public EmployeeCountsResponse Counts { get; set; } = new();
        public GenderCountsResponse Genders { get; set; } = new();
        public IncidentCountsResponse Incidents { get; set; } = new();
    }

    public class EmployeeCountsResponse
    {
        public int Total { get; set; }
        public int Active { get; set; }
        public int Pending { get; set; }
        public int Inactive { get; set; }
    }

    public class GenderCountsResponse
    {
        public decimal Male { get; set; }
        public decimal Female { get; set; }
    }

    public class IncidentCountsResponse
    {
        public int WithoutUser { get; set; }
        public int Expired { get; set; }
        public int ExpiringSoon { get; set; }
        public int Total { get; set; }
    }
}
