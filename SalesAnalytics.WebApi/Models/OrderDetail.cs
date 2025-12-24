using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesAnalytics.WebApi.Models
{
    [Table("tbl_transaction_order_detail")]
    public class OrderDetail
    {
        [Key]
        [Column("order_detail_id")]
        public long OrderDetailId { get; set; }
        [Column("order_id")]
        public long OrderId { get; set; }
        [Column("product_id")]
        public long ProductId { get; set; }
        [Column("region_id")]
        public long RegionId { get; set; }
        [Column("quantity")]
        public int Quantity { get; set; }
        [Column("unit_price")]
        public decimal UnitPrice { get; set; }
        [Column("discount")]
        public decimal Discount { get; set; }
        [Column("shipping_cost")]
        public decimal ShippingCost { get; set; }
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}