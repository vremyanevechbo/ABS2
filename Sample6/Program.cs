using System;
using System.Threading;
// Класс BankAccount
public class BankAccount
{
    // Поля класса
    private string accountNumber; // Номер счета
    private string owner;          // Владелец
    private decimal balance;       // Баланс
    // Конструктор
    public BankAccount(string accountNumber, string owner, decimal initialBalance)
    {
        this.accountNumber = accountNumber;
        this.owner = owner;
        this.balance = initialBalance;
    }
    // Свойства для доступа к полям
    public string AccountNumber => accountNumber;
    public string Owner => owner;
    public decimal Balance => balance;
    // Метод для пополнения счета
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма пополнения должна быть положительной.");
            return;
        }
        balance += amount;
        Console.WriteLine($"Счет пополнен на {amount:F2}. Новый баланс: {balance:F2}");
    }
    // Метод для снятия средств
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма снятия должна быть положительной.");
            return;
        }
        if (amount > balance)
        {
            Console.WriteLine("Недостаточно средств для снятия.");
            return;
        }
        balance -= amount;
        Console.WriteLine($"Снято {amount:F2}. Новый баланс: {balance:F2}");
    }
    // Метод для отображения информации о счете
    public void DisplayAccountInfo()
    {
        Console.WriteLine($"Номер счета: {accountNumber}");
        Console.WriteLine($"Владелец: {owner}");
        Console.WriteLine($"Баланс: {balance:F2}");
    }
}
// Класс Program
class Program
{
    static void Main()
    {
        // Массив имен и фамилий мужского пола
        string[] firstNames = { "Иван", "Сергей", "Александр", "Дмитрий", "Михаил" };
        string[] lastNames = { "Иванов", "Петров", "Сидоров", "Кузнецов", "Семенов" };
        Random random = new Random();
        // Создание и тестирование 5 аккаунтов
        for (int i = 0; i < 5; i++)
        {
            // Генерация случайного ФИО
            string firstName = firstNames[random.Next(firstNames.Length)];
            string lastName = lastNames[random.Next(lastNames.Length)];
            string fullName = $"{firstName} {lastName}";
            // Генерация случайного номера счета и начального баланса
            string accountNumber = random.Next(100000000, 999999999).ToString();
            decimal initialBalance = random.Next(1000, 10001) + (decimal)random.NextDouble();
            // Создание объекта BankAccount
            BankAccount account = new BankAccount(accountNumber, fullName, initialBalance);
            // Отображение информации о счете с задержкой
            account.DisplayAccountInfo();
            Console.WriteLine();
            // Генерация случайной задержки от 1 до 10 секунд
            int delay = random.Next(1000, 10001);
            Thread.Sleep(delay);
            // Пример операций со счетом
            decimal depositAmount = random.Next(100, 1001) + (decimal)random.NextDouble();
            account.Deposit(depositAmount);
            delay = random.Next(1000, 10001);
            Thread.Sleep(delay);
            decimal withdrawAmount = random.Next(100, (int)account.Balance + 1) + (decimal)random.NextDouble();
            account.Withdraw(withdrawAmount);
            delay = random.Next(1000, 10001);
            Thread.Sleep(delay);
        }
    }
}
