using System;
using System.Collections.Generic;

namespace JavaAPI.Models;

public partial class UserTable
{
    public int UserId { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public string? Email { get; set; }

    public string? Nric { get; set; }

    public string? Gender { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<BankAccountTable> BankAccountTables { get; set; } = new List<BankAccountTable>();

    public virtual ICollection<NotificationTable> NotificationTables { get; set; } = new List<NotificationTable>();
}
