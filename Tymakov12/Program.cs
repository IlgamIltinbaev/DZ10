using BankClass;
using BookClass;
using FabricClass;
using RationalClass;
using ComplexClass;
using SorterClass;
using Transfers;
namespace Tymakov
{
    class Program
    {
        static void Test121()
        {
            BankAccount account1 = BankAccountFactory.CreateAccount(1000, BankAccountType.Валютный);
            BankAccount account2 = BankAccountFactory.CreateAccount(1000, BankAccountType.Текущий);
            BankAccount account3 = BankAccountFactory.CreateAccount(1500, BankAccountType.Временный);
            BankAccount account4 = account1;
            Console.WriteLine("\n1. Информация о счетах через ToString():");
            Console.WriteLine($"Счет 1: {account1}");
            Console.WriteLine($"Счет 2: {account2}");
            Console.WriteLine($"Счет 3: {account3}");
            Console.WriteLine("\n2. Тестирование оператора ==:");
            Console.WriteLine($"account1 == account2: {account1 == account2}");
            Console.WriteLine($"account1 == account3: {account1 == account3}");
            Console.WriteLine($"account1 == account4: {account1 == account4}");
            Console.WriteLine($"account1 == null: {account1 == null}");
            Console.WriteLine("\n3. Тестирование оператора !=:");
            Console.WriteLine($"account1 != account2: {account1 != account2}");
            Console.WriteLine($"account1 != account3: {account1 != account3}");
            Console.WriteLine($"account1 != account4: {account1 != account4}");
            Console.WriteLine("\n4. Тестирование метода Equals():");
            Console.WriteLine($"account1.Equals(account2): {account1.Equals(account2)}");
            Console.WriteLine($"account1.Equals(account3): {account1.Equals(account3)}");
            Console.WriteLine($"account1.Equals(account4): {account1.Equals(account4)}");
            Console.WriteLine($"account1.Equals(null): {account1.Equals(null)}");
            Console.WriteLine("\n5. Тестирование GetHashCode():");
            Console.WriteLine($"HashCode account1: {account1.GetHashCode()}");
            Console.WriteLine($"HashCode account2: {account2.GetHashCode()}");
            Console.WriteLine($"HashCode account3: {account3.GetHashCode()}");
            Console.WriteLine($"Хеш-коды account1 и account2 разные: {account1.GetHashCode() != account2.GetHashCode()}");
            Console.WriteLine($"Хеш-коды account1 и account4 одинаковые: {account1.GetHashCode() == account4.GetHashCode()}");
            BankAccount nullAccount = null;
            Console.WriteLine("\n6. Тестирование с null значениями:");
            Console.WriteLine($"null == null: {nullAccount == null}");
            Console.WriteLine("\n7. Создание счета с идентичными данными:");
            BankAccount account5 = new BankAccount(1000, BankAccountType.Бюджетный);
            Console.WriteLine($"account1: {account1}");
            Console.WriteLine($"account5: {account5}");
            Console.WriteLine($"account1 == account5: {account1 == account5}");
            Console.WriteLine($"account1.Equals(account5): {account1.Equals(account5)}");
        }
        static void Test122()
        {
            Rational r1 = new Rational(1, 2);
            Rational r2 = new Rational(3, 4);
            Rational r3 = new Rational(2, 4);
            Rational r4 = new Rational(-2, 3);
            Rational r5 = new Rational(5, 1);
            Console.WriteLine($"({r1}) + ({r2}) = {r1 + r2}");
            Console.WriteLine($"({r1}) + ({r5}) = {r1 + r5}");
            Console.WriteLine($"({r2}) - ({r1}) = {r2 - r1}");
            Console.WriteLine($"({r1}) - ({r4}) = {r1 - r4}");
            Console.WriteLine($"({r1}) * ({r2}) = {r1 * r2}");
            Console.WriteLine($"({r4}) * ({r5}) = {r4 * r5}");
            Console.WriteLine($"({r1}) / ({r2}) = {r1 / r2}");
            Console.WriteLine($"({r5}) / ({r1}) = {r5 / r1}");
            Console.WriteLine($"({r5}) % ({r1}) = {r5 % r1}");
            Console.WriteLine($"({r2}) % ({r1}) = {r2 % r1}");
            Rational r6 = new Rational(3, 2);
            Console.WriteLine($"r6 = {r6}");
            Console.WriteLine($"r6++ = {r6++}");
            Console.WriteLine($"После r6++: r6 = {r6}");
            Console.WriteLine($"++r6 = {++r6}");
            Console.WriteLine($"r6-- = {r6--}");
            Console.WriteLine($"После r6--: r6 = {r6}");
            Console.WriteLine($"({r1}) == ({r3}): {r1 == r3}");
            Console.WriteLine($"({r1}) == ({r2}): {r1 == r2}");
            Console.WriteLine($"({r1}) != ({r2}): {r1 != r2}");
            Console.WriteLine($"({r1}) < ({r2}): {r1 < r2}");
            Console.WriteLine($"({r2}) > ({r1}): {r2 > r1}");
            Console.WriteLine($"({r1}) <= ({r3}): {r1 <= r3}");
            Console.WriteLine($"({r2}) >= ({r1}): {r2 >= r1}");
            float f1 = (float)r1;
            float f2 = (float)r2;
            int i1 = (int)r5;
            int i2 = (int)new Rational(7, 2);
            Console.WriteLine($"(float){r1} = {f1}");
            Console.WriteLine($"(float){r2} = {f2}");
            Console.WriteLine($"(int){r5} = {i1}");
            Console.WriteLine($"(int)7/2 = {i2}");
            Console.WriteLine($"r1.Equals(r3): {r1.Equals(r3)}");
            Console.WriteLine($"r1.Equals(r2): {r1.Equals(r2)}");
            Console.WriteLine("\n7. Дополнительные методы:");
            Console.WriteLine($"Абсолютное значение {r4}: {r4.Abs()}");
            Console.WriteLine($"Обратная дробь к {r1}: {r1.Reciprocal()}");
            Console.WriteLine($"{r2} в квадрате: {r2.Pow(2)}");
            Console.WriteLine($"{r2} в степени -1: {r2.Pow(-1)}");
            Console.WriteLine("\n8. Особые случаи:");
            try
            {
                Rational invalid = new Rational(1, 0);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка создания дроби: {ex.Message}");
            }

            try
            {
                Rational divisionByZero = r1 / new Rational(0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка деления: {ex.Message}");
            }
        }
        static void Testdz121()
        {
            Complex c1 = new Complex(3, 4);
            Complex c2 = new Complex(1, -2);
            Complex c3 = new Complex(0, 5);
            Complex c4 = new Complex(-2, 0);
            Complex c5 = new Complex(3, 4);
            Console.WriteLine($"c1 = {c1}");
            Console.WriteLine($"c2 = {c2}");
            Console.WriteLine($"c3 = {c3}");
            Console.WriteLine($"c4 = {c4}");
            Console.WriteLine($"c5 = {c5}");
            Complex sum = c1 + c2;
            Console.WriteLine($"({c1}) + ({c2}) = {sum}");
            Complex diff = c1 - c2;
            Console.WriteLine($"({c1}) - ({c2}) = {diff}");
            Complex product = c1 * c2;
            Console.WriteLine($"({c1}) * ({c2}) = {product}");
            Complex product2 = c1 * c3;
            Console.WriteLine($"({c1}) * ({c3}) = {product2}");
            Console.WriteLine($"c1 == c2: {c1 == c2}");
            Console.WriteLine($"c1 == c5: {c1 == c5}");
            Console.WriteLine($"c1 != c2: {c1 != c2}");
            Console.WriteLine($"c1.Equals(c5): {c1.Equals(c5)}");
            Console.WriteLine($"c1.Equals(c2): {c1.Equals(c2)}");
            Complex zero = new Complex(0, 0);
            Complex realOnly = new Complex(5, 0);
            Complex imagOnly = new Complex(0, -3);
            Console.WriteLine($"Нуль: {zero}");
            Console.WriteLine($"Только действительная часть: {realOnly}");
            Console.WriteLine($"Только мнимая часть: {imagOnly}");
            Complex c6 = new Complex(-1, -1);
            Complex c7 = new Complex(2, -3);
            Complex result = c6 * c7;
            Console.WriteLine($"({c6}) * ({c7}) = {result}");
        }
        static void Testdz122()
        {
            Book[] books = new Book[]
            {
            new Book("Война и мир", "Лев Толстой", "Эксмо"),
            new Book("Преступление и наказание", "Федор Достоевский", "АСТ")
            };

            BookCollection collection = new BookCollection(books);

            // Сортировка по названию
            collection.Sort((a, b) => a.Title.CompareTo(b.Title));
            collection.PrintBooks();
        }
        static void Main()
        {
            Test121();
            Test122();
            Testdz121();
            Testdz122();
        }
    }
}