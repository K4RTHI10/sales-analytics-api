using Microsoft.AspNetCore.Mvc;
using SalesAnalytics.WebApi.Data;
using SalesAnalytics.WebApi.Services;

namespace SalesAnalytics.WebApi.Controllers
{
    [ApiController]
    [Route("api/data")]
    public class DataController : ControllerBase
    {
        private readonly ICsvImportService csvImportService;
        public DataController(ICsvImportService csvImportService)
        {
            this.csvImportService = csvImportService;
        }

        [HttpPost("import-data")]
        public async Task<IActionResult> ImportData([FromQuery] string filePath, [FromQuery] int batchSize)
        {
            await csvImportService.ImportDataAsync(filePath, batchSize);
            return Ok(DataManager.ImportCompleted);
        }
    }
}