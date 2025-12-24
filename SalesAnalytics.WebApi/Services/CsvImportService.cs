using CsvHelper;
using System.Globalization;
using SalesAnalytics.WebApi.Data;
using SalesAnalytics.WebApi.Models;
using Microsoft.EntityFrameworkCore;
using SalesAnalytics.WebApi.AppModels;


namespace SalesAnalytics.WebApi.Services
{
    public interface ICsvImportService
    {
        Task ImportDataAsync(string filePath, int batchSize);
    }

    public class CsvImportService : ICsvImportService
    {
        private readonly AppDbContext appDbContext;
        private readonly ILogger<CsvImportService> logger;

        public CsvImportService(AppDbContext appDbContext, ILogger<CsvImportService> logger)
        {
            this.appDbContext = appDbContext;
            this.logger = logger;
        }

        public async Task ImportDataAsync(string filePath, int batchSize)
        {
            if (batchSize == 0) { return; }

            List<OrderDetail> orderDetails = [];
            int processedCount = 0;

            LogDataRefresh log = await CreateLog(DataManager.InProgress);
            try
            {
                var existingCustomers = await GetCustomers();
                var existingProducts = await GetProducts();
                var existingRegions = await GetRegions();
                var existingOrders = await GetOrderHeaders();

                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                var records = csv.GetRecords<CsvDataModel>();

                foreach (var r in records)
                {
                    if (!existingCustomers.TryGetValue(r.CustomerCode, out var customerId))
                    {
                        customerId = await CreateCustomer(r);
                        existingCustomers[r.CustomerCode] = customerId;
                    }
                    if (!existingProducts.TryGetValue(r.ProductCode, out var productId))
                    {
                        productId = await CreateProduct(r);
                        existingProducts[r.ProductCode] = productId;
                    }
                    if (!existingRegions.TryGetValue(r.Region, out var regionId))
                    {
                        regionId = await CreateRegion(r.Region);
                        existingRegions[r.Region] = regionId;
                    }


                    if (!DateTime.TryParseExact(r.OrderDate.Trim(), DataManager.DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                    { logger.LogWarning($"Invalid OrderDate {r.OrderDate}"); continue; }
                    var orderDate = DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);

                    if (!existingOrders.TryGetValue(r.OrderCode, out var order))
                    {
                        order = await CreateOrderHeader(r, customerId, orderDate);
                        existingOrders[r.OrderCode] = order;
                    }

                    bool exists = await appDbContext.OrderDetails.AnyAsync(d => d.OrderId == order.OrderId && d.ProductId == productId && d.RegionId == regionId);
                    if (!exists) { orderDetails.Add(await GetDetailObj(order.OrderId, productId, regionId, r)); }

                    processedCount++;
                    if (orderDetails.Count >= batchSize)
                    {
                        await SaveDetails(orderDetails);
                        orderDetails.Clear();
                    }
                }
                if (orderDetails.Count > 0) { await SaveDetails(orderDetails); }

                log.Status = DataManager.Success;
                log.RecordsCount = processedCount;
                log.CompletedAt = DateTime.UtcNow;
                await appDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Status = DataManager.Failed;
                log.ErrorMsg = ex.Message;
                await appDbContext.SaveChangesAsync();

                logger.LogError(ex, DataManager.ImportFailed);
            }
        }
        private async Task<Dictionary<string, long>> GetCustomers()
        {
            return await appDbContext.Customers.ToDictionaryAsync(c => c.CustomerCode, c => c.CustomerId);
        }
        private async Task<Dictionary<string, long>> GetProducts()
        {
            return await appDbContext.Products.ToDictionaryAsync(p => p.ProductCode, p => p.ProductId);
        }
        private async Task<Dictionary<string, long>> GetRegions()
        {
            return await appDbContext.Regions.ToDictionaryAsync(r => r.RegionName, r => r.RegionId);
        }
        private async Task<Dictionary<string, OrderHeader>> GetOrderHeaders()
        {
            return await appDbContext.OrderHeaders.ToDictionaryAsync(o => o.OrderCode);
        }

        private async Task<long> CreateCustomer(CsvDataModel csvData)
        {
            Customer customer = new()
            {
                CustomerCode = csvData.CustomerCode,
                CustomerName = csvData.CustomerName,
                CustomerEmail = csvData.CustomerEmail,
                CustomerAddress = csvData.CustomerAddress,
                CreatedAt = DateTime.UtcNow
            };
            appDbContext.Customers.Add(customer);
            await appDbContext.SaveChangesAsync();
            return customer.CustomerId;
        }
        private async Task<long> CreateProduct(CsvDataModel csvData)
        {
            Product product = new()
            {
                ProductCode = csvData.ProductCode,
                ProductName = csvData.ProductName,
                Category = csvData.Category,
                CreatedAt = DateTime.UtcNow
            };
            appDbContext.Products.Add(product);
            await appDbContext.SaveChangesAsync();
            return product.ProductId;
        }
        private async Task<long> CreateRegion(string regionName)
        {
            Region region = new()
            {
                RegionName = regionName,
                CreatedAt = DateTime.UtcNow
            };

            appDbContext.Regions.Add(region);
            await appDbContext.SaveChangesAsync();
            return region.RegionId;
        }

        private async Task<OrderHeader> CreateOrderHeader(CsvDataModel csvData, long customerId, DateTime orderDate)
        {
            OrderHeader order = new()
            {
                OrderCode = csvData.OrderCode,
                CustomerId = customerId,
                OrderDate = orderDate,
                PaymentMethod = csvData.PaymentMethod,
                CreatedAt = DateTime.UtcNow
            };
            appDbContext.OrderHeaders.Add(order);
            await appDbContext.SaveChangesAsync();
            return order;
        }
        private async Task<LogDataRefresh> CreateLog(string status)
        {
            var log = new LogDataRefresh
            {
                StartedAt = DateTime.UtcNow,
                Status = status,
                CreatedAt = DateTime.UtcNow
            };
            appDbContext.LogDataRefresh.Add(log);
            await appDbContext.SaveChangesAsync();
            return log;
        }

        private static async Task<OrderDetail> GetDetailObj(long orderId, long productId, long regionId, CsvDataModel csvData)
        {
            return new OrderDetail
            {
                OrderId = orderId,
                ProductId = productId,
                RegionId = regionId,
                Quantity = csvData.Quantity,
                UnitPrice = csvData.UnitPrice,
                Discount = csvData.Discount,
                ShippingCost = csvData.ShippingCost,
                CreatedAt = DateTime.UtcNow
            };
        }

        private async Task SaveDetails(List<OrderDetail> orderDetails)
        {
            await appDbContext.OrderDetails.AddRangeAsync(orderDetails);
            await appDbContext.SaveChangesAsync();
        }
    }
}
