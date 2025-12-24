using Microsoft.AspNetCore.Mvc;
using SalesAnalytics.WebApi.Services;

namespace SalesAnalytics.WebApi.Controllers
{
    [ApiController]
    [Route("api/analytics/revenue")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IRevenueService revenueService;
        public AnalyticsController(IRevenueService revenueService)
        {
            this.revenueService = revenueService;
        }

        [HttpGet("total")]
        public async Task<IActionResult> GetTotalRevenue([FromQuery] DateTimeOffset fromDate, [FromQuery] DateTimeOffset toDate)
        {
            var revenue = await revenueService.GetTotalRevenue(fromDate.UtcDateTime, toDate.UtcDateTime);
            return Ok(new { fromDate, toDate, totalRevenue = revenue });
        }

        [HttpGet("by-product")]
        public async Task<IActionResult> GetRevenueByProduct([FromQuery] DateTimeOffset fromDate, [FromQuery] DateTimeOffset toDate)
        {
            return Ok(await revenueService.GetRevenueByProduct(fromDate.UtcDateTime, toDate.UtcDateTime));
        }

        [HttpGet("by-category")]
        public async Task<IActionResult> GetRevenueByCategory([FromQuery] DateTimeOffset fromDate, [FromQuery] DateTimeOffset toDate)
        {
            return Ok(await revenueService.GetRevenueByCategory(fromDate.UtcDateTime, toDate.UtcDateTime));
        }

        [HttpGet("by-region")]
        public async Task<IActionResult> GetRevenueByRegion([FromQuery] DateTimeOffset fromDate, [FromQuery] DateTimeOffset toDate)
        {
            return Ok(await revenueService.GetRevenueByRegion(fromDate.UtcDateTime, toDate.UtcDateTime));
        }
    }
}