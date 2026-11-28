using System;
using System.Collections.Generic;
using System.Text;

namespace DemetreProjectC_.Modules;
public enum TransactionType
{
    Deposit,
    Withdrawal,
    Transfer,
}
public class Transactions
{

    public string Id { get; set; } = Guid.NewGuid().ToString();
    public TransactionType Type { get; set; }
    public string Username { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal BalanceAfterTransaction { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;

}
