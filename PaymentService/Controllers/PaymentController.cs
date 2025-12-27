using Microsoft.AspNetCore.Mvc;
using PaymentService.Models;
using PaymentService.Services;

namespace PaymentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IPaymentService _paymentProcessor;
    private readonly ILogger<AccountController> _log;

    public AccountController(IPaymentService paymentService, ILogger<AccountController> logger)
    {
        _paymentProcessor = paymentService;
        _log = logger;
    }

    [HttpPost]
    public async Task<ActionResult<AccountDetails>> RegisterAccount()
    {
        try
        {
            AccountDetails accountResult = await _paymentProcessor.RegisterAccountAsync();
            return Ok(accountResult);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to create account");
            return StatusCode(500, "Internal server error during account creation");
        }
    }

    [HttpGet("{clientId}")]
    public async Task<ActionResult<AccountDetails>> RetrieveAccount(Guid clientId)
    {
        try
        {
            var accountResult = await _paymentProcessor.RetrieveAccountAsync(clientId);
            if (accountResult == null)
            {
                return NotFound($"Account with ClientId {clientId} was not found");
            }
            return Ok(accountResult);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to retrieve account");
            return StatusCode(500, "Internal server error while fetching account");
        }
    }

    [HttpPost("deposit")]
    public async Task<ActionResult<BalanceDetails>> AddFunds([FromBody] MoneyTransferData request)
    {
        try
        {
            var balanceResult = await _paymentProcessor.AddFundsAsync(request);
            if (balanceResult == null)
            {
                return NotFound($"Account with ClientId {request.ClientIdentifier} was not found");
            }
            return Ok(balanceResult);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to deposit funds");
            return StatusCode(500, "Internal server error during deposit operation");
        }
    }

    [HttpGet("{clientId}/balance")]
    public async Task<ActionResult<BalanceDetails>> RetrieveAccountBalance(Guid clientId)
    {
        try
        {
            var balanceResult = await _paymentProcessor.RetrieveBalanceAsync(clientId);
            if (balanceResult == null)
            {
                return NotFound($"Account with ClientId {clientId} was not found");
            }
            return Ok(balanceResult);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to retrieve account balance");
            return StatusCode(500, "Internal server error while fetching balance");
        }
    }

    [HttpGet("health")]
    public IActionResult ServiceHealth()
    {
        return Ok(new
        {
            State = "Operational",
            Time = DateTime.UtcNow,
            Microservice = "Payment Service",
            ApiVersion = "1.0.0"
        });
    }
}