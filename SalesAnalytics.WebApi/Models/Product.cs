using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesAnalytics.WebApi.Models
{
    [Table("tbl_product")]
    public class Product
    {
        [Key]
        [Column("product_id")]
        public long ProductId { get; set; }
        [Column("product_code")]
        public string ProductCode { get; set; } = string.Empty;
        [Column("product_name")]
        public string ProductName { get; set; } = string.Empty;
        [Column("category")]
        public string Category { get; set; } = string.Empty;
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}