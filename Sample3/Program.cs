using System;
// Класс Author
class Author
{
    // Поля
    private string name;
    private int birthYear;
    // Конструктор
    public Author(string name, int birthYear)
    {
        this.name = name;
        this.birthYear = birthYear;
    }
    // Метод для получения информации об авторе
    public string GetInfo()
    {
        return $"{name}, год рождения: {birthYear}";
    }
}
// Класс Book
class Book
{
    // Поля
    private string title;
    private int releaseYear;
    private Author author;
    // Конструктор
    public Book(string title, int releaseYear, Author author)
    {
        this.title = title;
        this.releaseYear = releaseYear;
        this.author = author;
    }
    // Метод для получения информации о книге
    public string GetInfo()
    {
        return $"Название: {title}, год выпуска: {releaseYear}, Автор: {author.GetInfo()}";
    }
}
// Класс Program
class Program
{
    static void Main()
    {
        // Создание объектов Author
        Author author1 = new Author("Лев Толстой", 1828);
        Author author2 = new Author("Фёдор Достоевский", 1821);
        Author author3 = new Author("Антон Чехов", 1860);
        // Создание объектов Book
        Book book1 = new Book("Война и мир", 1869, author1);
        Book book2 = new Book("Преступление и наказание", 1866, author2);
        Book book3 = new Book("Чайка", 1896, author3);
        // Вывод информации об авторах и книгах
        Console.WriteLine("Информация о книгах:");
        Console.WriteLine(book1.GetInfo());
        Console.WriteLine(book2.GetInfo());
        Console.WriteLine(book3.GetInfo());
    }
}
