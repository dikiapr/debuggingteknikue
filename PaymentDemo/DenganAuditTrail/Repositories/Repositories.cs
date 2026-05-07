namespace DenganAuditTrail.Repositories;

using DenganAuditTrail.Models;

public class AccountRepository
{
    private static readonly List<Account> _accounts = new()
    {
        new Account { Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001"), Nama = "Budi Santoso",  Balance = 500_000 },
        new Account { Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002"), Nama = "Siti Rahayu",   Balance = 150_000 },
        new Account { Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003"), Nama = "Eko Prasetyo",  Balance = 0       },
    };

    public Task<Account?> GetAsync(Guid id) =>
        Task.FromResult(_accounts.FirstOrDefault(a => a.Id == id));

    public Task UpdateAsync(Account account) =>
        Task.CompletedTask;

    public List<Account> GetAll() => _accounts;
}

public class TransactionRepository
{
    private static readonly List<Transaction> _transactions = new();

    public Task SaveAsync(Transaction tx)
    {
        _transactions.Add(tx);
        return Task.CompletedTask;
    }

    public List<Transaction> GetAll() => _transactions;
}
