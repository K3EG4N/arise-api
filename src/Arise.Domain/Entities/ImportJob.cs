using Arise.Domain.Common;

namespace Arise.Domain.Entities
{
    public class ImportJob : BaseEntity
    {
        public Guid ImportJobId { get; set; }
        public ImportType Type { get; set; }
        public string FileName { get; set; } = null!; 
        public string BlobPath { get; set; } = null!;
        public Guid RequestedBy { get; set; }
        public User RequestedByUser { get; set; } = null!;
        public ImportStatus Status { get; set; } = ImportStatus.Pending;
        public int TotalRows { get; set; }
        public int SucceededRows { get; set; }
        public int FailedRows { get; set; }
        public string? Message { get; set; }
        public DateTime? FinishedAt { get; set; }
        public ICollection<ImportJobError> Errors { get; set; } = [];
    }

    public enum ImportType
    {
        Employees
    }

    public enum ImportStatus
    {
        Pending,
        Processing,
        Completed,
        CompletedWithErrors,
        Failed
    }
}
