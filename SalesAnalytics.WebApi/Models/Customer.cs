using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesAnalytics.WebApi.Models
{
    [Table("tbl_customer")]
    public class Customer
    {
        [Key]
        [Column("customer_id")]
        public long CustomerId { get; set; }
        [Column("customer_code")]
        public string CustomerCode { get; set; } = string.Empty;
        [Column("customer_name")]
        public string? CustomerName { get; set; }
        [Column("customer_email")]
        public string? CustomerEmail { get; set; }
        [Column("customer_address")]
        public string? CustomerAddress { get; set; }
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}