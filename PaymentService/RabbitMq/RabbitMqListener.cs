using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using PaymentService.Models;
using PaymentService.Data;

public class RabbitMqListener : BackgroundService
{
    private readonly IServiceScopeFactory _scopeProvider;
    private readonly ILogger<RabbitMqListener> _log;
    private IConnection _mqConnection;
    private IChannel _mqChannel;

    public RabbitMqListener(IServiceScopeFactory scopeFactory, ILogger<RabbitMqListener> logger)
    {
        _scopeProvider = scopeFactory;
        _log = logger;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        var connectionFactory = new ConnectionFactory()
        {
            HostName = "rabbit-mq",
            UserName = "rabbitmq",
            Password = "secret"
        };
        _mqConnection = await connectionFactory.CreateConnectionAsync();
        _mqChannel = await _mqConnection.CreateChannelAsync();

        await _mqChannel.QueueDeclareAsync(queue: "order-to-payment-queue",
                              durable: false,
                              exclusive: false,
                              autoDelete: false,
                              arguments: null);

        await base.StartAsync(cancellationToken);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var messageConsumer = new AsyncEventingBasicConsumer(_mqChannel);
        messageConsumer.ReceivedAsync += async (channel, eventArgs) =>
        {
            try
            {
                string messageContent = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                _log.LogInformation($"Received message from order-to-payment-queue: {messageContent}");

                using var serviceScope = _scopeProvider.CreateScope();
                var databaseContext = serviceScope.ServiceProvider.GetRequiredService<PaymentDataContext>();

                var incomingEvent = new IncomingEvent
                {
                    EventType = "OrderCreated",
                    EventData = messageContent,
                    ReceivedOnUtc = DateTime.UtcNow,
                    Processed = false
                };
                databaseContext.IncomingMessages.Add(incomingEvent);
                await databaseContext.SaveChangesAsync();

                await _mqChannel.BasicAckAsync(eventArgs.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error processing message in PaymentService Listener");
            }
        };

        _mqChannel.BasicConsumeAsync(queue: "order-to-payment-queue", autoAck: false, consumer: messageConsumer);
        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _mqChannel?.CloseAsync();
        _mqConnection?.CloseAsync();
        base.Dispose();
    }
}