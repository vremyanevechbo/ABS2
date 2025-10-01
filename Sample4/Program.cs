using System;
// Интерфейс IDrawable
interface IDrawable
{
    void Draw();
}
// Класс Circle
class Circle : IDrawable
{
    private double radius;
    public Circle(double radius)
    {
        this.radius = radius;
    }
    public void Draw()
    {
        Console.WriteLine("Рисуем круг:");
        int diameter = (int)(radius * 2);
        for (int y = 0; y <= diameter; y++)
        {
            for (int x = 0; x <= diameter; x++)
            {
                double distance = Math.Sqrt((x - radius) * (x - radius) + (y - radius) * (y - radius));
                if (distance < radius)
                {
                    Console.Write("*");
                }
                else
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }
    }
}
// Класс Rectangle
class Rectangle : IDrawable
{
    private double width;
    private double height;
    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }
    public void Draw()
    {
        Console.WriteLine("Рисуем прямоугольник:");
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
// Класс Triangle
class Triangle : IDrawable
{
    private double baseLength;
    private double height;
    public Triangle(double baseLength, double height)
    {
        this.baseLength = baseLength;
        this.height = height;
    }
    public void Draw()
    {
        Console.WriteLine("Рисуем треугольник:");
        for (int i = 0; i < height; i++)
        {
            int spaces = (int)(baseLength / 2) - i;
            for (int j = 0; j < spaces; j++)
            {
                Console.Write(" ");
            }
            for (int j = 0; j < (i * 2) + 1; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
// Класс Program
class Program
{
    static void Main()
    {
        Console.WriteLine("Введите параметры фигур:");
        // Ввод радиуса круга
        Console.Write("Радиус круга: ");
        double radius = Convert.ToDouble(Console.ReadLine());
        IDrawable circle = new Circle(radius);
        // Ввод ширины и высоты прямоугольника
        Console.Write("Ширина прямоугольника: ");
        double width = Convert.ToDouble(Console.ReadLine());
        Console.Write("Высота прямоугольника: ");
        double height = Convert.ToDouble(Console.ReadLine());
        IDrawable rectangle = new Rectangle(width, height);
        // Ввод основания и высоты треугольника
        Console.Write("Основание треугольника: ");
        double baseLength = Convert.ToDouble(Console.ReadLine());
        Console.Write("Высота треугольника: ");
        double triangleHeight = Convert.ToDouble(Console.ReadLine());
        IDrawable triangle = new Triangle(baseLength, triangleHeight);
        // Вызов метода Draw() для каждой фигуры
        Console.WriteLine();
        circle.Draw();
        Console.WriteLine();
        rectangle.Draw();
        Console.WriteLine();
        triangle.Draw();
    }
}
