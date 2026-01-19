using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JavaAPI.Models;
using JavaAPI.ViewModel;

namespace JavaAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        public JavaApiContext db;

        public AdminController(JavaApiContext _db)
        {
            db = _db;
        }


        [HttpPost]
        public IActionResult Login([FromBody] LoginParam loginParam)
        {
            try
            {
                var user = db.AdminTables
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

                return Ok(new
                {
                    Message = "Login successful!",
                });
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
        public IActionResult CreateAdmin([FromBody] CreateAdminParam Form)
        {
            try
            {
                string HashUserPassword = HashPassword(Form.Password);

                db.AdminTables.Add(new AdminTable
                {
                    UserName = Form.UserName,
                    Password = HashUserPassword,
                });
                db.SaveChanges();
                return Ok("Admin created successfully!");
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

