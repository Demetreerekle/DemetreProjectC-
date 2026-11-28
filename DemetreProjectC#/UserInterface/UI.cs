using DemetreProjectC_.Modules;
using DemetreProjectC_.Services;
using System.Globalization;

namespace DemetreProjectC_.UserInterface;

public class UI
{
    private readonly Auth _authService;
    private readonly BankService _bankService;
    private readonly LoanService _loanService;
    private readonly TransactionService _transactionService;
    private readonly SessionService _sessionService;

    public UI(
        Auth authService,
        BankService bankService,
        LoanService loanService,
        TransactionService transactionService,
        SessionService sessionService)
    {
        _authService = authService;
        _bankService = bankService;
        _loanService = loanService;
        _transactionService = transactionService;
        _sessionService = sessionService;
    }

    public void Run()
    {
        while (true)
        {
            if (!_sessionService.IsAuthenticated)
            {
                ShowAuthMenu();
            }
            else if (_sessionService.CurrentUser!.Role == UserRole.Admin)
            {
                ShowAdminMenu();
            }
            else
            {
                ShowClientMenu(_sessionService.CurrentUser);
            }
        }
    }

    private void ShowAuthMenu()
    {
        Console.Clear();
        Console.WriteLine("=== ATM BANK SYSTEM ===");
        Console.WriteLine("1. Register (Client / Admin)");
        Console.WriteLine("2. Login");
        Console.WriteLine("3. Exit");
        Console.Write("\nChoose an option: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                HandleRegister();
                break;
            case "2":
                HandleLogin();
                break;
            case "3":
                Environment.Exit(0);
                break;
            default:
                Pause("Invalid option.");
                break;
        }
    }

    private void HandleRegister()
    {
        Console.Write("Enter username: ");
        string username = Console.ReadLine() ?? "";

        Console.Write("Enter PIN: ");
        string pin = Console.ReadLine() ?? "";

        Console.Write("Select role (1 = client, 2 = admin): ");
        string roleChoice = Console.ReadLine()?.Trim() ?? "1";
        UserRole role = roleChoice == "2" ? UserRole.Admin : UserRole.User;

        decimal initialBalance = 0m;
        if (role == UserRole.User)
        {
            Console.Write("Initial deposit amount: ");
            decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out initialBalance);
        }

        if (_authService.Register(username, pin, role, initialBalance, out string error))
            Pause($"Registered successfully as {role.ToString().ToLower()}.");
        else
            Pause($"Error: {error}");
    }

    private void HandleLogin()
    {
        Console.Write("Username: ");
        string username = Console.ReadLine() ?? "";

        Console.Write("PIN: ");
        string pin = Console.ReadLine() ?? "";

        var user = _authService.Login(username, pin);
        if (user is null)
        {
            Pause("Invalid username or PIN.");
            return;
        }

        _sessionService.Login(user);
        Pause($"Welcome, {user.Username} ({user.Role.ToString().ToLower()}).");
    }

    private void ShowClientMenu(User client)
    {
        Console.Clear();
        Console.WriteLine($"=== CLIENT MENU ({client.Username}) ===");
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Deposit");
        Console.WriteLine("3. Withdraw");
        Console.WriteLine("4. Request Loan");
        Console.WriteLine("5. My Loans & Transactions");
        Console.WriteLine("6. Logout");
        Console.Write("\nChoose an option: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                Pause($"Current balance: {_bankService.CheckBalance(client):F2}");
                break;

            case "2":
                if (ReadDecimal("Deposit amount: ", out decimal depAmount))
                {
                    bool ok = _bankService.Deposit(client, depAmount, out _);
                    Pause(ok ? $"Deposited {depAmount:F2}. Balance: {client.Balance:F2}" : "Deposit failed.");
                }
                break;

            case "3":
                if (ReadDecimal("Withdrawal amount: ", out decimal withAmount))
                {
                    bool ok = _bankService.Withdraw(client, withAmount, out _);
                    Pause(ok ? $"Withdrew {withAmount:F2}. Balance: {client.Balance:F2}" : "Withdrawal failed (check balance).");
                }
                break;

            case "4":
                if (ReadDecimal("Requested loan amount: ", out decimal loanAmount))
                {
                    bool ok = _loanService.RequestLoan(client.Username, loanAmount, out _);
                    Pause(ok ? "Loan request submitted." : "Loan request failed.");
                }
                break;

            case "5":
                Console.WriteLine("\n--- MY LOANS ---");
                foreach (var loan in _loanService.GetLoansByUser(client.Username))
                    Console.WriteLine($"ID: {loan.Id} | Amount: {loan.Amount:F2} | Status: {loan.Status} | {loan.RequestedAt:yyyy-MM-dd HH:mm}");

                Console.WriteLine("\n--- MY TRANSACTIONS ---");
                foreach (var x in _transactionService.GetByUser(client.Username))
                    Console.WriteLine($"[{x.Timestamp:yyyy-MM-dd HH:mm}] {x.Type} | {x.Amount:F2} | Balance: {x.BalanceAfterTransaction:F2}");

                Pause();
                break;

            case "6":
                _sessionService.Logout();
                break;

            default:
                Pause("Invalid option.");
                break;
        }
    }

    private void ShowAdminMenu()
    {
        Console.Clear();
        Console.WriteLine("=== ADMIN MENU ===");
        Console.WriteLine("1. View Pending Loan Requests");
        Console.WriteLine("2. Approve Loan Request");
        Console.WriteLine("3. Reject Loan Request");
        Console.WriteLine("4. Logout");
        Console.Write("\nChoose an option: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                var pending = _loanService.GetPendingLoans();
                Console.WriteLine("\n--- PENDING LOANS ---");
                if (pending.Count == 0)
                    Console.WriteLine("No pending loan requests.");
                else
                    for (int i = 0; i < pending.Count; i++)
                        Console.WriteLine($"{i + 1}. User: {pending[i].Username} | Amount: {pending[i].Amount:F2} | Requested: {pending[i].RequestedAt:yyyy-MM-dd HH:mm}");
                Pause();
                break;

            case "2":
                HandleLoanDecision(approve: true);
                break;

            case "3":
                HandleLoanDecision(approve: false);
                break;

            case "4":
                _sessionService.Logout();
                break;

            default:
                Pause("Invalid option.");
                break;
        }
    }

    private void HandleLoanDecision(bool approve)
    {
        var pending = _loanService.GetPendingLoans();
        if (pending.Count == 0)
        {
            Pause("No pending loan requests.");
            return;
        }

        Console.WriteLine(approve ? "\n--- APPROVE LOAN ---" : "\n--- REJECT LOAN ---");
        for (int i = 0; i < pending.Count; i++)
        {
            var l = pending[i];
            Console.WriteLine($"{i + 1}. User: {l.Username} | Amount: {l.Amount:F2} | Requested: {l.RequestedAt:yyyy-MM-dd HH:mm}");
        }
        Console.WriteLine("0. Cancel");
        Console.Write($"Select loan number to {(approve ? "approve" : "reject")}: ");

        if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > pending.Count)
        {
            Pause("Invalid selection.");
            return;
        }

        if (choice == 0)
            return;

        var selectedLoan = pending[choice - 1];
        bool ok = approve
            ? _loanService.ApproveLoan(selectedLoan, out string msg)
            : _loanService.RejectLoan(selectedLoan, out msg);

        Pause(ok ? msg : $"Error: {msg}");
    }

    private static bool ReadDecimal(string prompt, out decimal value)
    {
        Console.Write(prompt);
        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out value) || value <= 0)
        {
            Pause("Please enter a valid positive number.");
            value = 0;
            return false;
        }
        return true;
    }

    private static void Pause(string? message = null)
    {
        if (!string.IsNullOrWhiteSpace(message))
            Console.WriteLine($"\n{message}");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }
}