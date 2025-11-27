using System.Collections;
using BankClass;
using Transfers;
namespace FabricClass
{
    public class BankAccountFactory
    {
        private static Hashtable accounts = new Hashtable();
        private static ulong lastAccountNumber = 1000;
        private BankAccountFactory() { }
        public static BankAccount CreateAccount(decimal balance, BankAccountType type)
        {
            var account = new BankAccount(balance, type);
            accounts.Add(account.Id, account);
            return account;
        }
        public static BankAccount CreateAccount(BankAccountType type)
        {
            return CreateAccount(0, type);
        }
        public static void CloseAccount(ulong accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
                accounts.Remove(accountNumber);
        }
    }
}
