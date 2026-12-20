namespace Arise.Application.DTOs.Employee
{
    namespace Arise.Application.Dtos.Employee
    {
        public class EmployeeStatisticsDTO
        {
            public EmployeeCountsDto Counts { get; set; } = new();
            public GenderCountsDto Genders { get; set; } = new();
            public IncidentCountsDto Incidents { get; set; } = new();
        }

        public class EmployeeCountsDto
        {
            public int Total { get; set; }
            public int Active { get; set; }
            public int Pending { get; set; }
            public int Inactive { get; set; }
        }

        public class GenderCountsDto
        {
            public decimal Male { get; set; }
            public decimal Female { get; set; }
        }

        public class IncidentCountsDto
        {
            public int WithoutUser { get; set; }
            public int Expired { get; set; }
            public int ExpiringSoon { get; set; }
            public int Total { get; set; }
        }
    }
}
