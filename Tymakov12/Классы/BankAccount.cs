using Transfers;
namespace BankClass
{
    public class BankAccount
    {
        public static int _Id = 0;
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
            _Id++;
            byte[] bytes = new byte[16];
            BitConverter.GetBytes(_Id).CopyTo(bytes, 0);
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
        public override string ToString()
        {
            return $"Счет №{Id}: {Balance} руб., Тип: {_type}";
        }
        public override bool Equals(object obj)
        {
            return GetHashCode() == obj.GetHashCode();
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Balance, _type);
        }
        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }
        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }
    }
}