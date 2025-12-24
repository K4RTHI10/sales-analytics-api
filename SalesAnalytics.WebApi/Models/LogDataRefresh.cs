using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesAnalytics.WebApi.Models
{
    [Table("tbl_log_data_refresh")]
    public class LogDataRefresh
    {
        [Key]
        [Column("log_id")]
        public long LogId { get; set; }
        [Column("started_at")]
        public DateTime StartedAt { get; set; }
        [Column("completed_at")]
        public DateTime? CompletedAt { get; set; }
        [Column("status")]
        public string Status { get; set; } = string.Empty;
        [Column("records_count")]
        public int? RecordsCount { get; set; }
        [Column("error_msg")]
        public string? ErrorMsg { get; set; }
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

    }
}