using PaymentService.Data;
using PaymentService.Models;
using System.Text.Json;

namespace PaymentService.Services;

public class InboxProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeProvider;
    private readonly ILogger<InboxProcessor> _log;

    public InboxProcessor(IServiceScopeFactory scopeFactory, ILogger<InboxProcessor> logger)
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
                var databaseContext = currentScope.ServiceProvider.GetRequiredService<PaymentDataContext>();

                try
                {
                    var pendingMessages = databaseContext.IncomingMessages
                        .Where(x => !x.Processed)
                        .OrderBy(x => x.ReceivedOnUtc)
                        .Take(10)
                        .ToList();

                    if (pendingMessages.Any())
                    {
                        _log.LogInformation("Found {Count} messages to process in Inbox.", pendingMessages.Count);
                    }

                    foreach (var message in pendingMessages)
                    {
                        var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(message.EventData);
                        if (orderEvent == null)
                        {
                            _log.LogWarning("Failed to deserialize event for InboxMessage {Id}", message.Id);
                            continue;
                        }

                        var accountRecord = databaseContext.AccountRecords.FirstOrDefault(a => a.ClientIdentifier == orderEvent.ClientAccountId);
                        bool paymentSucceeded = false;
                        string? failureReason = null;

                        if (accountRecord == null)
                        {
                            failureReason = "Account not found";
                        }
                        else if (accountRecord.Balance < orderEvent.Cost)
                        {
                            failureReason = "Insufficient funds";
                        }
                        else
                        {
                            accountRecord.Balance -= orderEvent.Cost;
                            accountRecord.UpdatedAt = DateTime.UtcNow;
                            paymentSucceeded = true;
                        }

                        var outgoingEvent = new OutgoingEvent
                        {
                            EventType = "PaymentProcessed",
                            EventData = JsonSerializer.Serialize(new PaymentResultEvent
                            {
                                OrderId = orderEvent.OrderId,
                                ClientAccountId = orderEvent.ClientAccountId,
                                Cost = orderEvent.Cost,
                                Success = paymentSucceeded,
                                FailureReason = failureReason
                            }),
                            OccurredOnUtc = DateTime.UtcNow
                        };
                        databaseContext.OutgoingMessages.Add(outgoingEvent);

                        message.Processed = true;
                        message.ProcessedOnUtc = DateTime.UtcNow;
                    }
                    await databaseContext.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Error occurred in InboxProcessor.");
                }
            }
            await Task.Delay(1000, stoppingToken);
        }
    }
}