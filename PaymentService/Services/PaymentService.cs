using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Models;

namespace PaymentService.Services
{
    public class PaymentsService : IPaymentService
    {
        private readonly PaymentDataContext _db;
        private readonly ILogger<PaymentsService> _log;

        public PaymentsService(PaymentDataContext context, ILogger<PaymentsService> logger)
        {
            _db = context;
            _log = logger;
        }

        public async Task<AccountDetails> RegisterAccountAsync()
        {
            try
            {
                var newAccount = new Account
                {
                    ClientIdentifier = Guid.NewGuid(),
                    Balance = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _db.AccountRecords.Add(newAccount);
                await _db.SaveChangesAsync();

                _log.LogInformation("Account created successfully for ClientId: {ClientId}", newAccount.ClientIdentifier);

                return new AccountDetails
                {
                    ClientIdentifier = newAccount.ClientIdentifier,
                    Balance = newAccount.Balance,
                    CreatedAt = newAccount.CreatedAt,
                    UpdatedAt = newAccount.UpdatedAt
                };
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to create account");
                throw;
            }
        }

        public async Task<AccountDetails?> RetrieveAccountAsync(Guid clientId)
        {
            try
            {
                var accountRecord = await _db.AccountRecords
                    .FirstOrDefaultAsync(a => a.ClientIdentifier == clientId);

                if (accountRecord == null)
                {
                    _log.LogWarning("Account not found for ClientId: {ClientId}", clientId);
                    return null;
                }

                return new AccountDetails
                {
                    ClientIdentifier = accountRecord.ClientIdentifier,
                    Balance = accountRecord.Balance,
                    CreatedAt = accountRecord.CreatedAt,
                    UpdatedAt = accountRecord.UpdatedAt
                };
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to retrieve account for ClientId: {ClientId}", clientId);
                throw;
            }
        }

        public async Task<BalanceDetails?> AddFundsAsync(MoneyTransferData request)
        {
            var executionPlan = _db.Database.CreateExecutionStrategy();

            return await executionPlan.ExecuteAsync(async () =>
            {
                await using var dbTransaction = await _db.Database.BeginTransactionAsync();

                try
                {
                    var accountRecord = await _db.AccountRecords
                        .FirstOrDefaultAsync(a => a.ClientIdentifier == request.ClientIdentifier);

                    if (accountRecord == null)
                    {
                        _log.LogWarning("Account not found for deposit. ClientId: {ClientId}", request.ClientIdentifier);
                        return null;
                    }

                    accountRecord.Balance += request.TransferValue;
                    accountRecord.UpdatedAt = DateTime.UtcNow;

                    await _db.SaveChangesAsync();
                    await dbTransaction.CommitAsync();

                    _log.LogInformation("Deposit successful. ClientId: {ClientId}, Amount: {Amount}, New Balance: {Balance}",
                        request.ClientIdentifier, request.TransferValue, accountRecord.Balance);

                    return new BalanceDetails
                    {
                        ClientIdentifier = accountRecord.ClientIdentifier,
                        Balance = accountRecord.Balance
                    };
                }
                catch (Exception ex)
                {
                    await dbTransaction.RollbackAsync();
                    _log.LogError(ex, "Failed to process deposit for ClientId: {ClientId}", request.ClientIdentifier);
                    throw;
                }
            });
        }

        public async Task<BalanceDetails?> RetrieveBalanceAsync(Guid clientId)
        {
            try
            {
                var accountRecord = await _db.AccountRecords
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.ClientIdentifier == clientId);

                if (accountRecord == null)
                {
                    _log.LogWarning("Account not found for balance check. ClientId: {ClientId}", clientId);
                    return null;
                }

                return new BalanceDetails
                {
                    ClientIdentifier = accountRecord.ClientIdentifier,
                    Balance = accountRecord.Balance
                };
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to retrieve balance for ClientId: {ClientId}", clientId);
                throw;
            }
        }
    }
}