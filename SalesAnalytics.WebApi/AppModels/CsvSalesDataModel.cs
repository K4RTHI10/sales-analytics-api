using CsvHelper.Configuration.Attributes;

namespace SalesAnalytics.WebApi.AppModels
{
    public class CsvDataModel
    {
        [Name("Order ID")]
        public string OrderCode { get; set; } = string.Empty;
        [Name("Product ID")]
        public string ProductCode { get; set; } = string.Empty;
        [Name("Customer ID")]
        public string CustomerCode { get; set; } = string.Empty;
        [Name("Product Name")]
        public string ProductName { get; set; } = string.Empty;
        [Name("Category")]
        public string Category { get; set; } = string.Empty;
        [Name("Region")]
        public string Region { get; set; } = string.Empty;
        [Name("Date of Sale")]
        public string OrderDate { get; set; } = string.Empty;
        [Name("Quantity Sold")]
        public int Quantity { get; set; }
        [Name("Unit Price")]
        public decimal UnitPrice { get; set; }
        [Name("Discount")]
        public decimal Discount { get; set; }
        [Name("Shipping Cost")]
        public decimal ShippingCost { get; set; }
        [Name("Payment Method")]
        public string? PaymentMethod { get; set; }
        [Name("Customer Name")]
        public string? CustomerName { get; set; }
        [Name("Customer Email")]
        public string? CustomerEmail { get; set; }
        [Name("Customer Address")]
        public string? CustomerAddress { get; set; }
    }
}