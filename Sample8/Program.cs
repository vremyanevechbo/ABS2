using System;
using System.Collections.Generic;
using System.Linq;
// Класс StringArray
public class StringArray
{
    private string[] elements;
    // Конструктор для инициализации массива фиксированной длины
    public StringArray(int length)
    {
        if (length <= 0)
        {
            throw new ArgumentException("Длина массива должна быть положительной.");
        }
        elements = new string[length];
    }
    // Индексатор для доступа к элементам массива
    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= elements.Length)
            {
                throw new IndexOutOfRangeException("Индекс выходит за пределы массива.");
            }
            return elements[index];
        }
        set
        {
            if (index < 0 || index >= elements.Length)
            {
                throw new IndexOutOfRangeException("Индекс выходит за пределы массива.");
            }
            elements[index] = value;
        }
    }
    // Метод для получения длины массива
    public int Length => elements.Length;

    // Метод для сцепления двух массивов
    public static StringArray Concatenate(StringArray array1, StringArray array2)
    {
        StringArray result = new StringArray(array1.Length + array2.Length);
        for (int i = 0; i < array1.Length; i++)
        {
            result[i] = array1[i];
        }
        for (int i = 0; i < array2.Length; i++)
        {
            result[array1.Length + i] = array2[i];
        }
        return result;
    }
    // Метод для слияния двух массивов с исключением повторяющихся элементов
    public static StringArray Merge(StringArray array1, StringArray array2)
    {
        HashSet<string> uniqueElements = new HashSet<string>();
        foreach (var item in array1.elements)
        {
            uniqueElements.Add(item);
        }
        foreach (var item in array2.elements)
        {
            uniqueElements.Add(item);
        }
        StringArray result = new StringArray(uniqueElements.Count);
        int index = 0;
        foreach (var item in uniqueElements)
        {
            result[index++] = item;
        }
        return result;
    }
    // Метод для вывода элемента по заданному индексу
    public void PrintElement(int index)
    {
        Console.WriteLine(this[index]);
    }
    // Метод для вывода всего массива
    public void PrintArray()
    {
        Console.WriteLine("Элементы массива:");
        foreach (var element in elements)
        {
            Console.WriteLine(element);
        }
    }
}
// Класс Program
class Program
{
    static void Main()
    {
        // Создание и инициализация первого массива
        StringArray array1 = new StringArray(3);
        array1[0] = "Книга 1";
        array1[1] = "Книга 2";
        array1[2] = "Книга 3";
        // Создание и инициализация второго массива
        StringArray array2 = new StringArray(2);
        array2[0] = "Книга 2"; // Повторяющийся элемент
        array2[1] = "Книга 4";
        // Вывод первого массива
        Console.WriteLine("Первый массив:");
        array1.PrintArray();
        Console.WriteLine();
        // Вывод второго массива
        Console.WriteLine("Второй массив:");
        array2.PrintArray();
        Console.WriteLine();
        // Сцепление массивов
        StringArray concatenatedArray = StringArray.Concatenate(array1, array2);
        Console.WriteLine("Сцепленный массив:");
        concatenatedArray.PrintArray();
        Console.WriteLine();
        // Слияние массивов
        StringArray mergedArray = StringArray.Merge(array1, array2);
        Console.WriteLine("Слитый массив (без повторяющихся элементов):");
        mergedArray.PrintArray();
        Console.WriteLine();
        // Вывод элемента по индексу
        Console.WriteLine("Элемент по индексу 1 из первого массива:");
        array1.PrintElement(1);
    }
}
