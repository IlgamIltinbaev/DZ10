using System.Collections;
namespace Banking
{
    public class AccountFabric
    {
        private static Hashtable accounts = new Hashtable();
        public static Guid CreateAccount()
        {
            BankAccount Account = new BankAccount();
            accounts.Add(Account.Id, Account);
            return Account.Id;
        }
        public static Guid CreateAccount(decimal balance, AccountType type)
        {
            BankAccount Account = new BankAccount(balance,type);
            accounts.Add(Account.Id, Account);
            return Account.Id;
        }
        public static Guid CreateAccount(AccountType type)
        {
            BankAccount Account = new BankAccount(type);
            accounts.Add(Account.Id, Account);
            return Account.Id;
        }
        public static void CloseAccount(Guid id)
        {
            if(accounts.ContainsKey(id)) accounts.Remove(id);
        }
        
    }
}
