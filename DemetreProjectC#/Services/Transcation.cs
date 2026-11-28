using DemetreProjectC_.Modules;

namespace DemetreProjectC_.Services;

public class TransactionService
{
    private readonly List<Transactions> _transactions;
    private readonly FileService _fileService;

    public TransactionService(List<Transactions> transactions, FileService fileService)
    {
        _transactions = transactions ?? [];
        _fileService = fileService;
    }

    public void Record(string username, TransactionType type, decimal amount, decimal balanceAfter)
    {
        _transactions.Add(new Transactions
        {
            Username = username,
            Type = type,
            Amount = amount,
            BalanceAfterTransaction = balanceAfter,
            Timestamp = DateTime.Now
        });

        _fileService.SaveTransactions(_transactions);
    }

    public IEnumerable<Transactions> GetByUser(string username)
    {
        return _transactions
            .Where(t => t.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(t => t.Timestamp);
    }

    public IEnumerable<Transactions> GetAll()
    {
        return _transactions.OrderByDescending(t => t.Timestamp);
    }
}