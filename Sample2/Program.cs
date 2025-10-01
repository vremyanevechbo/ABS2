using System;
// Базовый класс Shape
abstract class Shape
{
    // Абстрактные методы для площади и периметра
    public abstract double Area();
    public abstract double Perimeter();
}
// Производный класс Circle
class Circle : Shape
{
    private double radius;
    // Конструктор
    public Circle(double radius)
    {
        this.radius = radius;
    }
    // Переопределение метода Area
    public override double Area()
    {
        return Math.PI * radius * radius;
    }
    // Переопределение метода Perimeter
    public override double Perimeter()
    {
        return 2 * Math.PI * radius;
    }
}
// Производный класс Rectangle
class Rectangle : Shape
{
    private double width;
    private double height;
    // Конструктор
    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }
    // Переопределение метода Area
    public override double Area()
    {
        return width * height;
    }
    // Переопределение метода Perimeter
    public override double Perimeter()
    {
        return 2 * (width + height);
    }
}
// Класс Program
class Program
{
    static void Main()
    {
        // Ввод радиуса круга
        Console.Write("Введите радиус круга: ");
        double radius = Convert.ToDouble(Console.ReadLine());
        Shape circle = new Circle(radius);
        // Ввод ширины и высоты прямоугольника
        Console.Write("Введите ширину прямоугольника: ");
        double width = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите высоту прямоугольника: ");
        double height = Convert.ToDouble(Console.ReadLine());
        Shape rectangle = new Rectangle(width, height);
        // Вывод площади и периметра круга
        Console.WriteLine("\nКруг:");
        Console.WriteLine($"Площадь: {circle.Area()}");
        Console.WriteLine($"Периметр: {circle.Perimeter()}");
        // Вывод площади и периметра прямоугольника
        Console.WriteLine("\nПрямоугольник:");
        Console.WriteLine($"Площадь: {rectangle.Area()}");
        Console.WriteLine($"Периметр: {rectangle.Perimeter()}");
    }
}
