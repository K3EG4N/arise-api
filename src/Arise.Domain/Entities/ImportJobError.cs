namespace Arise.Domain.Entities
{
    public class ImportJobError
    {
        public Guid ImportJobErrorId { get; set; }
        public Guid ImportJobId { get; set; }
        public ImportJob ImportJob { get; set; } = null!;
        public int RowNumber { get; set; }
        public string ColumnName { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}
