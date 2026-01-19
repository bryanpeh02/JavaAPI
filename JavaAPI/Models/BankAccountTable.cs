using System;
using System.Collections.Generic;

namespace JavaAPI.Models;

public partial class BankAccountTable
{
    public int AccountId { get; set; }

    public int? UserId { get; set; }

    public string? BankName { get; set; }

    public int? AccountNumber { get; set; }

    public string? AccountPassword { get; set; }

    public string? AccountType { get; set; }

    public decimal? AccountAmount { get; set; }

    public virtual ICollection<StatementTable> StatementTables { get; set; } = new List<StatementTable>();

    public virtual ICollection<TransactionTable> TransactionTables { get; set; } = new List<TransactionTable>();

    public virtual UserTable? User { get; set; }
}
