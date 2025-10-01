using System;
class Person
{
    // Поля
    private string name;
    private int age;
    private string address;
    // Метод для установки имени
    public void SetName(string name)
    {
        this.name = name;
    }
    // Метод для получения имени
    public string GetName()
    {
        return name;
    }
    // Метод для установки возраста
    public void SetAge(int age)
    {
        this.age = age;
    }
    // Метод для получения возраста
    public int GetAge()
    {
        return age;
    }
    // Метод для установки адреса
    public void SetAddress(string address)
    {
        this.address = address;
    }
    // Метод для получения адреса
    public string GetAddress()
    {
        return address;
    }
    // Метод для отображения информации о человеке
    public void DisplayInfo()
    {
        Console.WriteLine($"Имя: {name}, Возраст: {age}, Адрес: {address}");
    }
}
class Program
{
    static void Main()
    {
        // Создание объектов класса Person
        Person person1 = new Person();
        person1.SetName("Даник");
        person1.SetAge(17);
        person1.SetAddress("Общага");
        Person person2 = new Person();
        person2.SetName("Захар");
        person2.SetAge(17);
        person2.SetAddress("Далеко");
        // Вывод информации о людях
        Console.WriteLine("Информация о людях:");
        person1.DisplayInfo();
        person2.DisplayInfo();
    }
}
