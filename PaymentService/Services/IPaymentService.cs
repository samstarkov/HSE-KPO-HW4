using PaymentService.Models;

namespace PaymentService.Services
{
    public interface IPaymentService
    {
        Task<AccountDetails> RegisterAccountAsync();
        Task<AccountDetails?> RetrieveAccountAsync(Guid clientId);
        Task<BalanceDetails?> AddFundsAsync(MoneyTransferData request);
        Task<BalanceDetails?> RetrieveBalanceAsync(Guid clientId);
    }
}