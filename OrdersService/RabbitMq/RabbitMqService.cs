using System.Text.Json;
using System.Text;
using RabbitMQ.Client;

namespace OrdersService.RabbitMq;

public class RabbitMqService : IRabbitMqService
{
    public async Task PublishObjectAsync(object data)
    {
        string jsonData = JsonSerializer.Serialize(data);
        await PublishTextAsync(jsonData);
    }

    public async Task PublishTextAsync(string messageText)
    {
        var connectionFactory = new ConnectionFactory()
        {
            HostName = "rabbit-mq",
            Password = "secret",
            UserName = "rabbitmq"
        };

        using IConnection mqConnection = await connectionFactory.CreateConnectionAsync();
        using IChannel mqChannel = await mqConnection.CreateChannelAsync();

        await mqChannel.QueueDeclareAsync(
            queue: "order-to-payment-queue",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        byte[] messageBytes = Encoding.UTF8.GetBytes(messageText);

        await mqChannel.BasicPublishAsync(
            exchange: "",
            routingKey: "order-to-payment-queue",
            mandatory: false,
            basicProperties: new BasicProperties(),
            body: messageBytes);
    }
}