using Transfers;
namespace BankClass
{
    class BankAccount
    {
        private static int _accountnumber = 0;
        public Guid Id { get; }
        public decimal Balance = 0;
        private BankAccountType _type = BankAccountType.Временный;
        internal BankAccount()
        {
            Id = GenerateNewID();
        }
        internal BankAccount(decimal balance)
        {
            Id = GenerateNewID();
            Balance = balance;
        }
        internal BankAccount(BankAccountType type)
        {
            Id = GenerateNewID();
            _type = type;
        }
        internal BankAccount(decimal balance, BankAccountType type)
        {
            Id = GenerateNewID();
            Balance = balance;
            _type = type;
        }
        private Guid GenerateNewID()
        {
            _accountnumber++;
            byte[] bytes = new byte[16];
            BitConverter.GetBytes(_accountnumber).CopyTo(bytes, 0);
            return new Guid(bytes);
        }
        public void WithdrewFromBankAccount(decimal amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Недостаточно средств");
            }
            else
            {
                Balance -= amount;
            }
        }
        public void PutOnBankAccount(decimal amount)
        {
            Balance += amount;
        }
        public void Translation(BankAccount sender_bank, decimal amount)
        {
            sender_bank.WithdrewFromBankAccount(amount);
            PutOnBankAccount(amount);
        }
        public void PrintInfo()
        {
            Console.WriteLine($"ID: {Id};\nBalance: {Balance}$;\nType: {_type};");
        }
    }
}
