using DemetreProjectC_.Modules;
using System.Globalization;

namespace DemetreProjectC_.Services;

public class FileService
{
    private readonly string _usersPath;
    private readonly string _transactionsPath;
    private readonly string _loansPath;

    public FileService()
    {
        string baseDir = AppContext.BaseDirectory;
        _usersPath = Path.Combine(baseDir, "users.txt");
        _transactionsPath = Path.Combine(baseDir, "transactions.txt");
        _loansPath = Path.Combine(baseDir, "loans.txt");
    }

    public List<User> LoadUsers()
    {
        if (!File.Exists(_usersPath))
        {
            var defaultUsers = new List<User>
            {
                new() { Username = "admin", Password = "0000", Role = UserRole.Admin, Balance = 0m }
            };
            SaveUsers(defaultUsers);
            return defaultUsers;
        }

        var users = new List<User>();
        foreach (string line in File.ReadAllLines(_usersPath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split('|');
            if (parts.Length < 4) continue;

            if (Enum.TryParse<UserRole>(parts[2], true, out var role) &&
                decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var balance))
            {
                users.Add(new User
                {
                    Username = parts[0],
                    Password = parts[1],
                    Role = role,
                    Balance = balance
                });
            }
        }
        return users;
    }

    public void SaveUsers(List<User> users)
    {
        var lines = users.Select(u =>
            $"{u.Username}|{u.Password}|{u.Role}|{u.Balance.ToString(CultureInfo.InvariantCulture)}");
        File.WriteAllLines(_usersPath, lines);
    }

    public List<Transactions> LoadTransactions()
    {
        if (!File.Exists(_transactionsPath))
            return new List<Transactions>();

        var list = new List<Transactions>();
        foreach (string line in File.ReadAllLines(_transactionsPath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split('|');
            if (parts.Length < 6) continue;

            if (Enum.TryParse<TransactionType>(parts[2], true, out var type) &&
                decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) &&
                decimal.TryParse(parts[4], NumberStyles.Any, CultureInfo.InvariantCulture, out var balanceAfter) &&
                DateTime.TryParse(parts[5], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date))
            {
                list.Add(new Transactions
                {
                    Id = parts[0],
                    Username = parts[1],
                    Type = type,
                    Amount = amount,
                    BalanceAfterTransaction = balanceAfter,
                    Timestamp = date
                });
            }
        }
        return list;
    }

    public void SaveTransactions(List<Transactions> transactions)
    {
        var lines = transactions.Select(t =>
            $"{t.Id}|{t.Username}|{t.Type}|{t.Amount.ToString(CultureInfo.InvariantCulture)}|{t.BalanceAfterTransaction.ToString(CultureInfo.InvariantCulture)}|{t.Timestamp:O}");
        File.WriteAllLines(_transactionsPath, lines);
    }

    public List<Loan> LoadLoans()
    {
        if (!File.Exists(_loansPath))
            return new List<Loan>();

        var list = new List<Loan>();
        foreach (string line in File.ReadAllLines(_loansPath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split('|');
            if (parts.Length < 5) continue;

            if (decimal.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) &&
                Enum.TryParse<LoanStatus>(parts[3], true, out var status) &&
                DateTime.TryParse(parts[4], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date))
            {
                list.Add(new Loan
                {
                    Id = parts[0],
                    Username = parts[1],
                    Amount = amount,
                    Status = status,
                    RequestedAt = date
                });
            }
        }
        return list;
    }

    public void SaveLoans(List<Loan> loans)
    {
        var lines = loans.Select(l =>
            $"{l.Id}|{l.Username}|{l.Amount.ToString(CultureInfo.InvariantCulture)}|{l.Status}|{l.RequestedAt:O}");
        File.WriteAllLines(_loansPath, lines);
    }
}