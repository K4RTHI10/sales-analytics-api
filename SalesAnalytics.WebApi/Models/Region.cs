using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesAnalytics.WebApi.Models
{
    [Table("tbl_region")]
    public class Region
    {
        [Key]
        [Column("region_id")]
        public long RegionId { get; set; }
        [Column("region_name")]
        public string RegionName { get; set; } = string.Empty;
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}