using System;
using System.Collections.Generic;
using System.Linq;
// Класс Book
public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
    public override string ToString()
    {
        return $"{Title} by {Author}, published in {Year}";
    }
}
// Класс Library
public class Library
{
    private List<Book> books;
    public Library()
    {
        books = new List<Book>();
    }
    // Метод для добавления книги
    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine($"Книга '{book.Title}' добавлена в библиотеку.");
    }
    // Метод для удаления книги
    public void RemoveBook(Book book)
    {
        if (books.Remove(book))
        {
            Console.WriteLine($"Книга '{book.Title}' удалена из библиотеки.");
        }
        else
        {
            Console.WriteLine($"Книга '{book.Title}' не найдена в библиотеке.");
        }
    }
    // Метод для поиска книг по автору
    public List<Book> FindBooksByAuthor(string author)
    {
        return books.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();
    }
    // Метод для поиска книг по году издания
    public List<Book> FindBooksByYear(int year)
    {
        return books.Where(b => b.Year == year).ToList();
    }
    // Метод для сортировки книг по году издания
    public void SortBooksByYear()
    {
        books = books.OrderBy(b => b.Year).ToList();
        Console.WriteLine("Книги отсортированы по году издания.");
    }
    // Метод для сортировки книг по автору
    public void SortBooksByAuthor()
    {
        books = books.OrderBy(b => b.Author).ToList();
        Console.WriteLine("Книги отсортированы по автору.");
    }
    // Метод для отображения всех книг
    public void DisplayBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Библиотека пуста.");
            return;
        }
        Console.WriteLine("Список книг в библиотеке:");
        foreach (var book in books)
        {
            Console.WriteLine(book);
        }
    }
}
// Класс Program
class Program
{
    static void Main()
    {
        Library myLibrary = new Library();
        // Добавление книг
        myLibrary.AddBook(new Book("Война и мир", "Лев Толстой", 1869));
        myLibrary.AddBook(new Book("1984", "Джордж Оруэлл", 1949));
        myLibrary.AddBook(new Book("Мастер и Маргарита", "Михаил Булгаков", 1967));
        // Отображение всех книг
        myLibrary.DisplayBooks();
        Console.WriteLine();
        // Поиск книг по автору
        var orwellBooks = myLibrary.FindBooksByAuthor("Джордж Оруэлл");
        Console.WriteLine("Книги автора 'Джордж Оруэлл':");
        foreach (var book in orwellBooks)
        {
            Console.WriteLine(book);
        }
        Console.WriteLine();
        // Сортировка книг по году
        myLibrary.SortBooksByYear();
        myLibrary.DisplayBooks();
        Console.WriteLine();
        // Удаление книги
        myLibrary.RemoveBook(new Book("1984", "Джордж Оруэлл", 1949));
        myLibrary.DisplayBooks();
    }
}
