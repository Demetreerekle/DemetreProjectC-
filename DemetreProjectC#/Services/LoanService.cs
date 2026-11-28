using DemetreProjectC_.Modules;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemetreProjectC_.Services;


public class LoanService
{
    private readonly List<Loan> _loans;
    private readonly List<User> _users;
    private readonly FileService _fileService;
    private readonly TransactionService _transactionService;

    public LoanService(
        List<Loan> loans,
        List<User> users,
        FileService fileService,
        TransactionService transactionService)
    {
        _loans = loans;
        _users = users;
        _fileService = fileService;
        _transactionService = transactionService;
    }

    public bool RequestLoan(string username, decimal amount, out string message)
    {
        if (amount <= 0)
        {
            message = "Loan amount must be greater than 0.";
            return false;
        }

        _loans.Add(new Loan
        {
            Id = Guid.NewGuid().ToString("N")[..8],
            Username = username,
            Amount = amount,
            Status = LoanStatus.Pending,
            RequestedAt = DateTime.Now
        });

        _fileService.SaveLoans(_loans);
        message = "Loan request submitted and waiting for admin approval.";
        return true;
    }

    public List<Loan> GetPendingLoans()
    {
        return _loans
            .Where(l => l.Status == LoanStatus.Pending)
            .OrderBy(l => l.RequestedAt)
            .ToList();
    }

    public List<Loan> GetLoansByUser(string username)
    {
        return _loans
            .Where(l => l.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(l => l.RequestedAt)
            .ToList();
    }

    public bool ApproveLoan(Loan loan, out string message)
    {
        if (loan.Status != LoanStatus.Pending)
        {
            message = "This loan is no longer pending.";
            return false;
        }

        var borrower = _users.FirstOrDefault(u =>
            u.Username.Equals(loan.Username, StringComparison.OrdinalIgnoreCase));
        if (borrower is null)
        {
            message = "Borrower account not found.";
            return false;
        }

        loan.Status = LoanStatus.Approved;
        borrower.Balance += loan.Amount;

        _fileService.SaveLoans(_loans);
        _fileService.SaveUsers(_users);
        _transactionService.Record(borrower.Username, TransactionType.Deposit, loan.Amount, borrower.Balance);

        message = $"Loan approved. {loan.Amount:F2} added to {borrower.Username}.";
        return true;
    }

    public bool ApproveLoan(string loanId, out string message)
    {
        var loan = _loans.FirstOrDefault(l => l.Id == loanId);
        if (loan is null)
        {
            message = "Pending loan with that ID was not found.";
            return false;
        }

        return ApproveLoan(loan, out message);
    }

    public bool RejectLoan(Loan loan, out string message)
    {
        if (loan.Status != LoanStatus.Pending)
        {
            message = "This loan is no longer pending.";
            return false;
        }

        loan.Status = LoanStatus.Rejected;
        _fileService.SaveLoans(_loans);
        message = $"Loan for {loan.Username} rejected.";
        return true;
    }

    public bool RejectLoan(string loanId, out string message)
    {
        var loan = _loans.FirstOrDefault(l => l.Id == loanId);
        if (loan is null)
        {
            message = "Pending loan with that ID was not found.";
            return false;
        }

        return RejectLoan(loan, out message);
    }
}