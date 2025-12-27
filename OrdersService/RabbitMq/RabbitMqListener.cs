using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using OrdersService.Models;
using OrdersService.Data;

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

        await _mqChannel.QueueDeclareAsync(queue: "payment-to-order-queue",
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
                var messageContent = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                _log.LogInformation($"Received message from payment-to-order-queue: {messageContent}");

                var paymentEvent = JsonSerializer.Deserialize<PaymentResultEvent>(messageContent);

                using var serviceScope = _scopeProvider.CreateScope();
                var databaseContext = serviceScope.ServiceProvider.GetRequiredService<OrderDataContext>();

                var orderRecord = await databaseContext.OrderRecords.FindAsync(paymentEvent.OrderId);
                if (orderRecord != null)
                {
                    orderRecord.OrderStatus = paymentEvent.Success ? OrderState.Paid : OrderState.Failed;
                    await databaseContext.SaveChangesAsync();
                }

                await _mqChannel.BasicAckAsync(eventArgs.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error processing message in OrdersService Listener");
            }
        };

        _mqChannel.BasicConsumeAsync(queue: "payment-to-order-queue", autoAck: false, consumer: messageConsumer);
        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _mqChannel?.CloseAsync();
        _mqConnection?.CloseAsync();
        base.Dispose();
    }
}