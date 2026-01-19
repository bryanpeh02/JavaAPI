using System;
using System.Collections.Generic;

namespace JavaAPI.Models;

public partial class AdminTable
{
    public int AdminId { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }
}
