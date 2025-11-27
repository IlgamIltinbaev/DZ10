using System.Collections;
using BankClass;
using Transfers;
namespace FabricClass
{
    internal class BankAccountFabric
    {
        private static Hashtable accounts = new Hashtable();
        private BankAccountFabric() { }
        public static Guid CreateAccount()
        {
            BankAccount Account = new BankAccount();
            accounts.Add(Account.Id, Account);
            return Account.Id;
        }
        public static Guid CreateAccount(decimal balance, BankAccountType type)
        {
            BankAccount Account = new BankAccount(balance,type);
            accounts.Add(Account.Id, Account);
            return Account.Id;
        }
        public static Guid CreateAccount(BankAccountType type)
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
