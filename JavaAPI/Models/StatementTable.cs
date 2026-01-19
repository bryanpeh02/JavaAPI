using System;
using System.Collections.Generic;

namespace JavaAPI.Models;

public partial class StatementTable
{
    public int StatementId { get; set; }

    public int? AccountId { get; set; }

    public string? BankName { get; set; }

    public string? Month { get; set; }

    public decimal? TotalDepost { get; set; }

    public decimal? TotalWithdraw { get; set; }

    public decimal? OpenningBalance { get; set; }

    public decimal? ClosingBalance { get; set; }

    public virtual BankAccountTable? Account { get; set; }
}
