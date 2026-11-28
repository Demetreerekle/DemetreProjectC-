using DemetreProjectC_.Modules;

namespace DemetreProjectC_.Services;

public class BankService
{
    private readonly List<User> _users;
    private readonly FileService _fileService;
    private readonly TransactionService _transactionService;

    public BankService(List<User> users, FileService fileService, TransactionService transactionService)
    {
        _users = users;
        _fileService = fileService;
        _transactionService = transactionService;
    }

    public decimal CheckBalance(User user) => user.Balance;

    public bool Deposit(User user, decimal amount, out string message)
    {
        if (amount <= 0)
        {
            message = "Deposit amount must be greater than 0.";
            return false;
        }

        user.Balance += amount;
        _fileService.SaveUsers(_users);
        _transactionService.Record(user.Username, TransactionType.Deposit, amount, user.Balance);
        message = $"Deposited {amount:F2}. New balance: {user.Balance:F2}";
        return true;
    }

    public bool Withdraw(User user, decimal amount, out string message)
    {
        if (amount <= 0)
        {
            message = "Withdrawal amount must be greater than 0.";
            return false;
        }

        if (amount > user.Balance)
        {
            message = $"Insufficient balance. Available: {user.Balance:F2}";
            return false;
        }

        user.Balance -= amount;
        _fileService.SaveUsers(_users);
        _transactionService.Record(user.Username, TransactionType.Withdrawal, amount, user.Balance);
        message = $"Withdrew {amount:F2}. New balance: {user.Balance:F2}";
        return true;
    }
}