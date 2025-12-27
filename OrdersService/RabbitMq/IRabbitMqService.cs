namespace OrdersService.RabbitMq;

public interface IRabbitMqService
{
    Task PublishObjectAsync(object data);
    Task PublishTextAsync(string message);
}