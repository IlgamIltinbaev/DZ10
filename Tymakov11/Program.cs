using Banking;
using BuildingFabric;
using FabricClass;
using Building;
using Transfers;
namespace Tymakov
{
    class Program
    {
    static void Test111()
    {
        Guid acc1 = BankAccountFabric.CreateAccount(BankAccountType.Кредитный);
        Guid acc2 = BankAccountFabric.CreateAccount(1500, BankAccountType.Текущий);
        Console.WriteLine($"Счета созданы: {acc1}, {acc2}");
        BankAccountFabric.CloseAccount(acc1);
        Console.WriteLine($"Счет {acc1} закрыт.");
    }
    static void Test112()
    {
        Guid acc1 = AccountFabric.CreateAccount(AccountType.Кредитный);
        Guid acc2 = AccountFabric.CreateAccount(1500, AccountType.Временный);
        Guid acc3 = AccountFabric.CreateAccount(AccountType .Бюджетный);
        Console.WriteLine($"Созданы счета: {acc1}, {acc2}, {acc3}");
        AccountFabric.CloseAccount(acc1);
        Console.WriteLine($"Счет {acc1} закрыт.");
    }
    static void Testdz111()
    {
        ulong building1 = BuildCreator.CreateBuild(50, 10, 100, 4);
        ulong building2 = BuildCreator.CreateBuild(30, 5, 50, 2);

        Console.WriteLine($"Созданы здания: {building1}, {building2}");
        BuildCreator.RemoveBuilding(building1);
        Console.WriteLine($"Здание {building1} удалено.");
    }
    static void Testdz112()
    {
        ulong building1 = Creator.CreateBuild(50, 10, 100, 4);
        ulong building2 = Creator.CreateBuild(30, 5, 50, 2);

        Console.WriteLine($"Созданы здания: {building1}, {building2}");
        Creator.RemoveBuilding(building1);
        Console.WriteLine($"Здание {building1} удалено.");
    }
        static void Main()
        {
            Test111();
            Test112();
            Testdz111();
            Testdz112();
        }
    }
}