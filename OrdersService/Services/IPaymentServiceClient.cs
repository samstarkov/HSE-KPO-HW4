using OrdersService.Models;

namespace OrdersService.Services;

interface IPaymentServiceClient
{
    Task<AccountDetails?> RetrieveAccount(Guid id);
}