using System.ComponentModel.DataAnnotations;

namespace EcommerceWebAppProject.Models
{
    public class AuditLogs
    {
        [Key]
        public int AuditLogId { get; set; }

        public int? UserId { get; set; }

        [StringLength(100)]
        public string Action { get; set; } = string.Empty;

        [StringLength(100)]
        public string TableName { get; set; } = string.Empty;

        public int? RecordId { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}