using SalesAnalytics.WebApi.Services;

namespace SalesAnalytics.WebApi.BackgroundServices
{
    public class DataRefreshWorker : BackgroundService
    {
        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly ILogger<DataRefreshWorker> logger;

        public DataRefreshWorker(IServiceScopeFactory serviceScopeFactory, ILogger<DataRefreshWorker> logger)
        {
            this.serviceScopeFactory = serviceScopeFactory;
            this.logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = serviceScopeFactory.CreateScope();
                    var importDataService = scope.ServiceProvider.GetRequiredService<ICsvImportService>();

                    await importDataService.ImportDataAsync("", 5000);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Data refresh Worker failed");
                }
                await Task.Delay(TimeSpan.FromDays(1), cancellationToken);
            }
        }
    }
}