using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Transactions;
using JavaAPI.Models;
using JavaAPI.ViewModel;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace JavaAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        public JavaApiContext db;

        public UserController(JavaApiContext _db)
        {
            db = _db;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginParam loginParam)
        {
            try
            {
                var user = db.UserTables
                    .FirstOrDefault(x => x.UserName == loginParam.UserName);

                if (user == null)
                {
                    return BadRequest("User not found!");
                }

                bool isPasswordValid = VerifyPassword(loginParam.Password, user.Password);

                if (!isPasswordValid)
                {
                    return BadRequest("Invalid password!");
                }

                return Ok(new { userId = user.UserId, message = "Login successful" });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }


        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserParam Form)
        {
            try
            {
                if (!Regex.IsMatch(Form.Email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
                {
                    return BadRequest("Email Format Incorrect!");
                }

                if (db.UserTables.Any(x => x.Email == Form.Email))
                {
                    return BadRequest("Email Already Exists!");
                }

                if (!Regex.IsMatch(Form.Nric, @"^((\d{2}(?!0229))|([02468][048]|[13579][26])(?=0229))(0[1-9]|1[0-2])(0[1-9]|[12]\d|(?<!02)30|(?<!02|4|6|9|11)31)\-(\d{2})\-(\d{4})$"))
                {
                    return BadRequest("NRIC Format Incorrect!");
                }

                if (!Regex.IsMatch(Form.AccountNumber.ToString(), @"^[0-9]{10}$"))
                {
                    return BadRequest("Account Number Format Incorrect!");
                }

                if (db.BankAccountTables.Any(x => x.AccountNumber == Form.AccountNumber))
                {
                    return BadRequest("Account Number Already Exists!");
                }

                if (!Regex.IsMatch(Form.Password, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"))
                {
                    return BadRequest("Password Format Incorrect!");
                }


                string HashUserPassword = HashPassword(Form.Password);

                var user = new UserTable()
                {
                    UserName = Form.UserName,
                    Password = HashUserPassword,
                    Email = Form.Email,
                    Nric = Form.Nric,
                    Gender = Form.Gender,
                    Address = Form.Address,

                };

                db.UserTables.Add(user);
                db.SaveChanges();

                if (!Regex.IsMatch(Form.AccountPassword, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"))
                {
                    return BadRequest("Password Format Incorrect!");
                }

                if (Form.AccountAmount <= 300)
                {
                    return BadRequest("Account Amount must be more than 300");
                }

                string HashAccountPassword = HashPassword(Form.AccountPassword);

                var account = new BankAccountTable()
                {
                    UserId = user.UserId,
                    BankName = Form.BankName,
                    AccountNumber = Form.AccountNumber,
                    AccountPassword = HashAccountPassword,
                    AccountType = Form.AccountType,
                    AccountAmount = Form.AccountAmount,
                };

                db.BankAccountTables.Add(account);
                db.SaveChanges();

                return Ok("User Created Successfully!");

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    StackTrace = ex.StackTrace
                });
            }

        }

        [HttpPost]
        public IActionResult AddBankByID(int ID,[FromBody] AddBankParam addBankParam)
        {
            try
            {
                if (!Regex.IsMatch(addBankParam.AccountPassword, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"))
                {
                    return BadRequest("Password Format Incorrect!");
                }

                if (!Regex.IsMatch(addBankParam.AccountNumber.ToString(), @"^[0-9]{10}$"))
                {
                    return BadRequest("Account Number Format Incorrect!");
                }

                var bank = db.BankAccountTables.FirstOrDefault(x => x.UserId == ID);

                if (bank == null)
                {
                    return BadRequest("User Not Found!");
                }

                var accnum = db.BankAccountTables.FirstOrDefault(x => x.AccountNumber == addBankParam.AccountNumber);
                if (accnum != null)
                {
                    return BadRequest("Account Number Already Exists!");
                }

                string HashAccountPassword = HashPassword(addBankParam.AccountPassword);

                var account = new BankAccountTable()
                {
                    UserId = ID,
                    BankName = addBankParam.BankName,
                    AccountNumber = addBankParam.AccountNumber,
                    AccountPassword = HashAccountPassword,
                    AccountType = addBankParam.AccountType,
                    AccountAmount = addBankParam.AccountAmount,
                };
                db.BankAccountTables.Add(account);
                db.SaveChanges();
                return Ok("Bank Added Successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var user = db.UserTables
                    .Include(x => x.BankAccountTables)
                    .Select(x => new
                    {
                        x.UserId,
                        x.UserName,
                        x.Password,
                        x.Email,
                        x.Nric,
                        x.Gender,
                        x.Address,
                        BankAccountTable = x.BankAccountTables.Select(c => new
                        {
                            c.AccountId,
                            c.BankName,
                            c.AccountNumber,
                            c.AccountPassword,
                            c.AccountType,
                            c.AccountAmount
                        }).ToList(),
                    })
                    .ToList();

            return Ok(user);
        }

        [HttpGet]
        public IActionResult GetUserById(int id)
        {
            var user = db.UserTables
                   .Include(x => x.BankAccountTables)
                   .Where(x => x.UserId == id)
                   .Select(x => new
                   {
                       x.UserId,
                       x.UserName,
                       x.Password,
                       x.Email,
                       x.Nric,
                       x.Gender,
                       x.Address,
                       BankAccountTable = x.BankAccountTables.Select(c => new
                       {
                           c.AccountId,
                           c.BankName,
                           c.AccountNumber,
                           c.AccountPassword,
                           c.AccountType,
                           c.AccountAmount
                       }).ToList(),
                   })
                   .FirstOrDefault();

            if (user != null)
            {
                return Ok(user);
            }
            else
            {
                return NotFound("User Not Found!");
            }

        }


        [HttpPut]
        public IActionResult UpdateUser(int id, [FromBody] EditUserParam Form)
        {
            try
            {
                var user = db.UserTables.FirstOrDefault(x => x.UserId == id);
                if (user == null)
                {
                    return BadRequest("User not found!");
                }

                if (!string.IsNullOrWhiteSpace(Form.Password))
                {
                    if (!Regex.IsMatch(Form.Password, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"))
                    {
                        return BadRequest("Password Format Incorrect!");
                    }

                    user.Password = HashPassword(Form.Password);
                }

                if (!string.IsNullOrWhiteSpace(Form.Email) &&
                    !Regex.IsMatch(Form.Email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
                {
                    return BadRequest("Email Format Incorrect!");
                }

                if (!string.IsNullOrWhiteSpace(Form.Nric) &&
                    !Regex.IsMatch(Form.Nric, @"^((\d{2}(?!0229))|([02468][048]|[13579][26])(?=0229))(0[1-9]|1[0-2])(0[1-9]|[12]\d|(?<!02)30|(?<!02|4|6|9|11)31)\-(\d{2})\-(\d{4})$"))
                {
                    return BadRequest("NRIC Format Incorrect!");
                }

                user.UserName = !string.IsNullOrWhiteSpace(Form.UserName) ? Form.UserName : user.UserName;
                user.Email = !string.IsNullOrWhiteSpace(Form.Email) ? Form.Email : user.Email;
                user.Nric = !string.IsNullOrWhiteSpace(Form.Nric) ? Form.Nric : user.Nric;
                user.Gender = !string.IsNullOrWhiteSpace(Form.Gender) ? Form.Gender : user.Gender;
                user.Address = !string.IsNullOrWhiteSpace(Form.Address) ? Form.Address : user.Address;

                db.SaveChanges();
                return Ok("User Updated Successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }


        [HttpPut]
        public IActionResult ChangeBankPassword(int id, [FromBody] EditBankPasswordParam Form)
        {
            try
            {
                var bank = db.BankAccountTables.FirstOrDefault(x => x.AccountId == id);
                if (bank == null)
                {
                    return BadRequest("Bank not found!");
                }

                if (!string.IsNullOrWhiteSpace(Form.AccountPassword))
                {
                    if (!Regex.IsMatch(Form.AccountPassword, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"))
                    {
                        return BadRequest("Password Format Incorrect!");
                    }

                    bank.AccountPassword = HashPassword(Form.AccountPassword);
                }

                db.SaveChanges();
                return Ok("Bank Password Updated Successfully!");

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }


        










        //Method

        private string HashPassword(string password)
        {
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            return $"{Convert.ToBase64String(salt)}:{hashed}";
        }

        private bool VerifyPassword(string inputPassword, string storedHashedPassword)
        {
            var parts = storedHashedPassword.Split(':');
            if (parts.Length != 2)
            {
                return false;
            }

            string storedSalt = parts[0];
            string storedHash = parts[1];

            byte[] salt = Convert.FromBase64String(storedSalt);

            var hashedInput = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: inputPassword,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            return hashedInput == storedHash;
        }





    }
}
