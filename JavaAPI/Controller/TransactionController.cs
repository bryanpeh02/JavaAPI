using JavaAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JavaAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        public JavaApiContext db;

        public TransactionController(JavaApiContext _db)
        {
            db = _db;
        }

        public class TransferRequest
        {
            public int FromAccountNumber { get; set; }
            public int ToAccountNumber { get; set; }
            public decimal Amount { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> TransferMoney([FromBody] TransferRequest request)
        {
            const decimal fee = 0.11m;

            using (var transaction = await db.Database.BeginTransactionAsync())
            {
                try
                {
                    var fromAccount = await db.BankAccountTables.FirstOrDefaultAsync(a => a.AccountNumber == request.FromAccountNumber);

                    var toAccount = await db.BankAccountTables.FirstOrDefaultAsync(a => a.AccountNumber == request.ToAccountNumber);

                    if (fromAccount == null || toAccount == null)
                        return BadRequest("Bank Account Not Found!");

                    if (request.FromAccountNumber == request.ToAccountNumber)
                        return BadRequest("Cannot transfer to the same account!");

                    decimal totalAmount = request.Amount + fee;
                    if (fromAccount.AccountAmount < totalAmount)
                        return BadRequest("Insufficient Balance!");


                    fromAccount.AccountAmount -= totalAmount;
                    toAccount.AccountAmount += request.Amount;


                    var transactionLog = new TransactionTable
                    {
                        Senderaccount = fromAccount.AccountNumber,
                        Receiveraccount = toAccount.AccountNumber,
                        Amount = request.Amount,
                        TransactionFee = 0.11m,
                        TransactionType = "Transfer",
                        Timestamp = DateTime.UtcNow,
                        Description = $"Transfer from {fromAccount.BankName} ({fromAccount.AccountNumber}) to {toAccount.BankName} ({toAccount.AccountNumber})"
                    };

                    db.TransactionTables.Add(transactionLog);
                    await db.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return Ok("Transaction created successfully!");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Transaction failed: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
        }


        [HttpGet]
        public IActionResult GetAllTransactionsHistory()
        {
            return Ok(db.TransactionTables);
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactionHistoryByID(int userId)
        {
            var user = await db.UserTables.Include(u => u.BankAccountTables)
                                     .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return NotFound("User not found!");

            // Get the list of account numbers instead of account IDs
            var userAccountNumbers = user.BankAccountTables.Select(acc => acc.AccountNumber).ToList();

            // Fetch transactions where the user is either sender or receiver
            var transactions = await db.TransactionTables
                .Where(t => userAccountNumbers.Contains(t.Senderaccount) ||
                            userAccountNumbers.Contains(t.Receiveraccount))
                .OrderByDescending(t => t.Timestamp)
                .ToListAsync();

            return Ok(transactions);
        }



























    }
}