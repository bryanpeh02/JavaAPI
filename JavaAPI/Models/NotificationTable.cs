using System;
using System.Collections.Generic;

namespace JavaAPI.Models;

public partial class NotificationTable
{
    public int EmailId { get; set; }

    public int? UserId { get; set; }

    public int? TransactionId { get; set; }

    public DateTime? Timestamp { get; set; }

    public virtual TransactionTable? Transaction { get; set; }

    public virtual UserTable? User { get; set; }
}
