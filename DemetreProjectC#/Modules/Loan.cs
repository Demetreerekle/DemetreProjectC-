using System;
using System.Collections.Generic;
using System.Text;

namespace DemetreProjectC_.Modules;
public enum LoanStatus
{
    Pending,
    Approved,
    Rejected,
    
}
public class Loan
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Username { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }

    public DateTime RequestedAt { get; set; } = DateTime.Now;
    public LoanStatus Status { get; set; } = LoanStatus.Pending;

}
