using Microsoft.AspNetCore.Mvc;
using OrdersService.RabbitMq;

namespace OrdersService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RabbitMqController : ControllerBase
{
    private readonly IRabbitMqService _mqHandler;
    private readonly ILogger<RabbitMqController> _log;

    public RabbitMqController(IRabbitMqService rabbitMqService, ILogger<RabbitMqController> logger)
    {
        _mqHandler = rabbitMqService;
        _log = logger;
    }

    [HttpGet]
    [Route("[action]/{message}")]
    public async Task<IActionResult> PublishMessage(string message)
    {
        await _mqHandler.PublishTextAsync(message);
        return Ok("Message published");
    }
}