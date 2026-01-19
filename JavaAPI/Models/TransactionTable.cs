using System;
using System.Collections.Generic;

namespace JavaAPI.Models;

public partial class TransactionTable
{
    public int TransactionId { get; set; }

    public int? AccountId { get; set; }

    public int? Senderaccount { get; set; }

    public int? Receiveraccount { get; set; }

    public string? TransactionType { get; set; }

    public decimal? TransactionFee { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? Timestamp { get; set; }

    public string? Description { get; set; }

    public virtual BankAccountTable? Account { get; set; }

    public virtual ICollection<NotificationTable> NotificationTables { get; set; } = new List<NotificationTable>();
}
