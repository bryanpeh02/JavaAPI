using JavaAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JavaAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StatementController : ControllerBase
    {
        public JavaApiContext db;

        public StatementController(JavaApiContext _db)
        {
            db = _db;
        }
        public class StatementDto
        {
            public int StatementId { get; set; }
            public int? AccountId { get; set; }
            public string? BankName { get; set; }
            public string? Month { get; set; }
            public decimal? TotalDepost { get; set; }
            public decimal? TotalWithdraw { get; set; }
            public decimal? OpenningBalance { get; set; }
            public decimal? ClosingBalance { get; set; }
        }


        [HttpPost]
        public async Task<IActionResult> GenerateAllStatements()
        {
            var accounts = await db.BankAccountTables.ToListAsync();
            if (!accounts.Any())
                return NotFound("No bank accounts found!");

            var currentYear = DateTime.UtcNow.Year;
            var currentMonth = DateTime.UtcNow.Month;
            var previousMonth = currentMonth == 1 ? 12 : currentMonth - 1;
            var previousYear = currentMonth == 1 ? currentYear - 1 : currentYear;
            var currentMonthString = $"{currentYear}-{currentMonth:D2}";

            List<StatementTable> statements = new List<StatementTable>();

            foreach (var account in accounts)
            {
                var lastStatement = await db.StatementTables
                    .Where(s => s.AccountId == account.AccountId &&
                                s.Month == $"{previousYear}-{previousMonth:D2}")
                    .OrderByDescending(s => s.Month)
                    .FirstOrDefaultAsync();

                decimal openingBalance = lastStatement?.ClosingBalance ?? 0;

                var transactions = await db.TransactionTables
                    .Where(t => (t.Senderaccount == account.AccountId || t.Receiveraccount == account.AccountId) &&
                                t.Timestamp.HasValue &&
                                t.Timestamp.Value.Year == currentYear &&
                                t.Timestamp.Value.Month == currentMonth)
                    .ToListAsync();

                decimal totalDeposit = transactions
                    .Where(t => t.Receiveraccount == account.AccountId)
                    .Sum(t => t.Amount ?? 0);

                decimal totalWithdraw = transactions
                    .Where(t => t.Senderaccount == account.AccountId)
                    .Sum(t => (t.Amount ?? 0) + (t.TransactionFee ?? 0));

                decimal closingBalance = openingBalance + totalDeposit - totalWithdraw;

                var statement = new StatementTable
                {
                    AccountId = account.AccountId,
                    BankName = account.BankName,
                    Month = currentMonthString,
                    TotalDepost = totalDeposit,
                    TotalWithdraw = totalWithdraw,
                    OpenningBalance = openingBalance,
                    ClosingBalance = closingBalance
                };

                statements.Add(statement);
            }

            await db.StatementTables.AddRangeAsync(statements);
            await db.SaveChangesAsync();

            return Ok($"Statements for {currentMonthString} generated successfully for all users!");
        }


        [HttpGet]
        public async Task<IActionResult> GetAllStatements()
        {
            var statements = await db.StatementTables
                .OrderByDescending(s => s.Month)
                .ToListAsync();

            return Ok(statements);
        }


        [HttpGet]
        public async Task<IActionResult> GetUserStatementsByID(int userId)
        {
            var user = await db.UserTables.Include(u => u.BankAccountTables)
                                     .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return NotFound("User not found!");

            var userAccountIds = user.BankAccountTables.Select(acc => acc.AccountId).ToList();

            var statements = await db.StatementTables
                .Where(s => userAccountIds.Contains(s.AccountId.Value))
                .OrderByDescending(s => s.Month)
                .Select(s => new StatementDto
                {
                    StatementId = s.StatementId,
                    AccountId = s.AccountId,
                    BankName = s.BankName,
                    Month = s.Month,
                    TotalDepost = s.TotalDepost,
                    TotalWithdraw = s.TotalWithdraw,
                    OpenningBalance = s.OpenningBalance,
                    ClosingBalance = s.ClosingBalance
                })
                .ToListAsync();

            return Ok(statements);
        }

    }
}
