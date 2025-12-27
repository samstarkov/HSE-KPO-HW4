using OrdersService.Data;
using OrdersService.RabbitMq;

namespace OrdersService.Services;

public class OutboxProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeProvider;
    private readonly ILogger<OutboxProcessor> _log;

    public OutboxProcessor(
        IServiceScopeFactory scopeFactory,
        ILogger<OutboxProcessor> logger)
    {
        _scopeProvider = scopeFactory;
        _log = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var currentScope = _scopeProvider.CreateScope())
            {
                var databaseContext = currentScope.ServiceProvider.GetRequiredService<OrderDataContext>();
                var messageService = currentScope.ServiceProvider.GetRequiredService<IRabbitMqService>();

                var pendingMessages = databaseContext.OutgoingMessages
                    .Where(x => x.ProcessedOnUtc == null)
                    .OrderBy(x => x.OccurredOnUtc)
                    .Take(10)
                    .ToList();

                foreach (var message in pendingMessages)
                {
                    try
                    {
                        await messageService.PublishTextAsync(message.EventData);
                        message.ProcessedOnUtc = DateTime.UtcNow;
                    }
                    catch (Exception ex)
                    {
                        _log.LogError(ex, "Failed to send message OutboxMessageId: {Id}", message.Id);
                    }
                }
                await databaseContext.SaveChangesAsync();
            }
            await Task.Delay(1000, stoppingToken);
        }
    }
}