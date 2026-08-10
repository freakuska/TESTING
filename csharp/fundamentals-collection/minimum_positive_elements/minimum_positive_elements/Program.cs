using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Введите размер массива: ");
            int size = int.Parse(Console.ReadLine());

            if (size <= 0)
            {
                throw new ArgumentException("Размер массива должен быть положительным числом.");
            }

            double[] array = GenerateRandomArray(size, -10, 10);

            Console.WriteLine("Сгенерированный массив:");
            PrintArray(array);

            double[] minPositiveElements = FindAllMinPositiveElements(array);

            if (minPositiveElements.Length == 0)
            {
                Console.WriteLine("В массиве нет положительных элементов.");
            }
            else
            {
                Console.WriteLine("Минимальные положительные элементы:");
                PrintArray(minPositiveElements);
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: Введено некорректное значение. Пожалуйста, введите целое число.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла неожиданная ошибка: {ex.Message}");
        }
    }

    static double[] GenerateRandomArray(int size, double minValue, double maxValue)
    {
        Random random = new Random();
        double[] array = new double[size];

        for (int i = 0; i < size; i++)
        {
            array[i] = Math.Round(random.NextDouble() * (maxValue - minValue) + minValue, 2);
        }

        return array;
    }

    static double[] FindAllMinPositiveElements(double[] array)
    {
        double minPositive = double.MaxValue;
        int count = 0;

        foreach (double num in array)
        {
            if (num > 0 && num < minPositive)
            {
                minPositive = num;
                count = 1;
            }
            else if (num == minPositive)
            {
                count++;
            }
        }

        if (count == 0)
        {
            return Array.Empty<double>();
        }

        double[] result = new double[count];
        int index = 0;

        foreach (double num in array)
        {
            if (num == minPositive)
            {
                result[index++] = num;
            }
        }

        return result;
    }

    static void PrintArray(double[] array)
    {
        Console.WriteLine(string.Join(" ", array));
    }
}