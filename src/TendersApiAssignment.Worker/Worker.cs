using TendersApiAssignment.Application.Interfaces;

namespace TendersApiAssignment.Worker;

public class Worker(
    IServiceProvider serviceProvider,
    IConfiguration configuration,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalHours = configuration.GetValue("WorkerSettings:ImportIntervalHours", 24);
        
        var interval = TimeSpan.FromHours(intervalHours);

        logger.LogInformation("Worker started at: {time}. Import cycle set: {interval}", DateTimeOffset.Now, interval);
        
        using var timer = new PeriodicTimer(interval);

        do
        {
            try
            {
                logger.LogInformation("Starting cycle of worker: {Time}", DateTimeOffset.Now);
                
                using (var scope = serviceProvider.CreateScope())
                {
                    var importService = scope.ServiceProvider.GetRequiredService<ITenderImportService>();
                    
                    await importService.ImportTenderAsync(stoppingToken);
                }

                logger.LogInformation("Importing cycle finished with success. Waiting for the next one...");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Critical error of the service worker.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken) && !stoppingToken.IsCancellationRequested);
    }
}
