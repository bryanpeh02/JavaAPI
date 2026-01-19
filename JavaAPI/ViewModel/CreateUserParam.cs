namespace JavaAPI.ViewModel
{
    public class CreateUserParam
    {
        //create user
        public string? UserName { get; set; }

        public string? Password { get; set; }

        public string? Email { get; set; }

        public string? Nric { get; set; }

        public string? Gender { get; set; }

        public string? Address { get; set; }



        //create bank
        public string? BankName { get; set; }

        public int? AccountNumber { get; set; }

        public string? AccountPassword { get; set; }

        public string? AccountType { get; set; }

        public int? AccountAmount { get; set; }

    }
}
