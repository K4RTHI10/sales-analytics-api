using SalesAnalytics.WebApi.Data;
using Microsoft.EntityFrameworkCore;
using SalesAnalytics.WebApi.AppModels;

namespace SalesAnalytics.WebApi.Services
{
    public interface IRevenueService
    {
        Task<decimal> GetTotalRevenue(DateTime from, DateTime to);
        Task<List<RevenueResult>> GetRevenueByProduct(DateTime from, DateTime to);
        Task<List<RevenueResult>> GetRevenueByCategory(DateTime from, DateTime to);
        Task<List<RevenueResult>> GetRevenueByRegion(DateTime from, DateTime to);

    }
    public class RevenueService : IRevenueService
    {
        private readonly AppDbContext appDbContext;
        public RevenueService(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        public async Task<decimal> GetTotalRevenue(DateTime fromDate, DateTime toDate)
        {
            return await (from d in appDbContext.OrderDetails
                          join h in appDbContext.OrderHeaders on d.OrderId equals h.OrderId
                          where h.OrderDate >= fromDate && h.OrderDate <= toDate
                          select (d.Quantity * d.UnitPrice) - (d.Quantity * d.UnitPrice * d.Discount / 100) + d.ShippingCost).SumAsync();

        }
        public async Task<List<RevenueResult>> GetRevenueByProduct(DateTime fromDate, DateTime toDate)
        {
            return await (from d in appDbContext.OrderDetails
                          join h in appDbContext.OrderHeaders on d.OrderId equals h.OrderId
                          join p in appDbContext.Products on d.ProductId equals p.ProductId
                          where h.OrderDate >= fromDate && h.OrderDate <= toDate
                          group d by p.ProductCode into g
                          select new RevenueResult
                          {
                              Code = g.Key,
                              Revenue = g.Sum(d => (d.Quantity * d.UnitPrice) - (d.Quantity * d.UnitPrice * d.Discount / 100) + d.ShippingCost)
                          }).ToListAsync();
        }
        public async Task<List<RevenueResult>> GetRevenueByCategory(DateTime fromDate, DateTime toDate)
        {
            return await (from d in appDbContext.OrderDetails
                          join h in appDbContext.OrderHeaders on d.OrderId equals h.OrderId
                          join p in appDbContext.Products on d.ProductId equals p.ProductId
                          where h.OrderDate >= fromDate && h.OrderDate <= toDate
                          group d by p.Category into g
                          select new RevenueResult
                          {
                              Code = g.Key,
                              Revenue = g.Sum(d => (d.Quantity * d.UnitPrice) - (d.Quantity * d.UnitPrice * d.Discount / 100) + d.ShippingCost)
                          }).ToListAsync();
        }
        public async Task<List<RevenueResult>> GetRevenueByRegion(DateTime fromDate, DateTime toDate)
        {
            return await (from d in appDbContext.OrderDetails
                          join h in appDbContext.OrderHeaders on d.OrderId equals h.OrderId
                          join r in appDbContext.Regions on d.RegionId equals r.RegionId
                          where h.OrderDate >= fromDate && h.OrderDate <= toDate
                          group d by r.RegionName into g
                          select new RevenueResult
                          {
                              Code = g.Key,
                              Revenue = g.Sum(d => (d.Quantity * d.UnitPrice) - (d.Quantity * d.UnitPrice * d.Discount / 100) + d.ShippingCost)
                          }).ToListAsync();
        }
    }
}