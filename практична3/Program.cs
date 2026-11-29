using System;
using System.Text;

class Program
{
    // 1. Функція для переведення тексту в нижній регістр та виведення
    static void PrintLowerCase(string text)
    {
        string lowerText = text.ToLower();
        Console.WriteLine($"\nа) Текст у нижньому регістрі: {lowerText}");
    }

    // 2. Функція для знаходження та виведення слів із парною кількістю літер
    static void PrintWordsWithEvenLength(string text)
    {
        Console.WriteLine("\nб) Слова з парною кількістю літер:");

        // Розбиваємо текст на слова, ігноруючи розділові знаки та пробіли
        char[] separators = new char[] { ' ', '.', ',', '!', '?' };
        string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        bool foundEven = false;
        foreach (string word in words)
        {
            if (word.Length % 2 == 0)
            {
                Console.WriteLine(word);
                foundEven = true;
            }
        }

        if (!foundEven)
        {
            Console.WriteLine("Слів з парною кількістю літер не знайдено.");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        string repeatChoice;

        do
        {
            Console.Clear(); 

            Console.WriteLine("=== Робота з текстом ===");
            Console.Write("Введіть рядок тексту: ");
            string text = Console.ReadLine();

            // Виклик підпрограм (функцій)
            PrintLowerCase(text);
            PrintWordsWithEvenLength(text);

            Console.Write("\nБажаєте виконати програму ще раз? (так/ні): ");
            repeatChoice = Console.ReadLine().Trim().ToLower();

        } while (repeatChoice == "так" || repeatChoice == "т" || repeatChoice == "yes" || repeatChoice == "y");

        Console.WriteLine("\nДякуємо за використання програми! Натисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }
}
