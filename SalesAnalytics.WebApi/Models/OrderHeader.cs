using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesAnalytics.WebApi.Models
{
    [Table("tbl_transaction_order_header")]
    public class OrderHeader
    {
        [Key]
        [Column("order_id")]
        public long OrderId { get; set; }
        [Column("order_code")]
        public string OrderCode { get; set; } = string.Empty;
        [Column("customer_id")]
        public long CustomerId { get; set; }
        [Column("order_date")]
        public DateTime OrderDate { get; set; }
        [Column("payment_method")]
        public string? PaymentMethod { get; set; }
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}