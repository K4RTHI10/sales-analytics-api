using Microsoft.EntityFrameworkCore;
using SalesAnalytics.WebApi.Data;
using SalesAnalytics.WebApi.Services;
using SalesAnalytics.WebApi.BackgroundServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DevConnection")));

builder.Services.AddTransient<ICsvImportService, CsvImportService>();
builder.Services.AddTransient<IRevenueService, RevenueService>();
//builder.Services.AddHostedService<DataRefreshWorker>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(s =>
    {
        s.SwaggerEndpoint("/swagger/v1/swagger.json", "Sales Analytics API V1");
        s.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
