using System.ComponentModel.Design;
using System.Runtime.InteropServices;

namespace Lab1_Homework_Шишкин
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1 задание
            Console.WriteLine("Введие перове чило:");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите второе число:");
            int num2 = int.Parse(Console.ReadLine());

            int sum = num1 + num2;
            int dif = num1 - num2;
            int prod = num1 * num2;

            if (num2 != 0) ;
            {
                double div = (double)num1 / num2;
                Console.WriteLine($"Сумма:{sum}");
                Console.WriteLine($"Разность:{dif}");
                Console.WriteLine($"Произведение:{prod}");
                Console.WriteLine($"Частное:{div}");


            }
            // 2 задание
            {
                Console.WriteLine("Введите ваше имя");
                string name = Console.ReadLine();
                Console.WriteLine("Введите ваш возраст");
                string age = Console.ReadLine();
                Console.WriteLine("Введите Ваш любимый язык програмирования");
                string prog = Console.ReadLine();

                Console.WriteLine($"Привет {name}");
                Console.WriteLine($"Тебе {age} лет");
                Console.WriteLine($"Твой любимый язык програмирования {prog}");
            }
            // 3 задание 
            {
                Console.WriteLine("Введите первое число");
                int a = int.Parse(Console.ReadLine());

                Console.WriteLine("Введите второе число");
                int b = int.Parse(Console.ReadLine());

                Console.WriteLine("Введите третье число");
                int c = int.Parse(Console.ReadLine());

                int x = 5;

                int fx = a * x * x + b * x + c;

                Console.WriteLine($"Значение функции f({x}) = {fx}");


            }
            // 4 задание
            {
                Console.Write("Введите ваше имя: ");
                string name = Console.ReadLine();

                Console.Write("Введите ваш возраст: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Введите ваш город: ");
                string city = Console.ReadLine();

                Console.Write("Введите ваше любимое число: ");
                int favoriteNumber = int.Parse(Console.ReadLine());

                Console.Write("Введите температуру в °C: ");
                double temperatureCelsius = double.Parse(Console.ReadLine());

               
                int ageNextYear = age + 1;
                int squaredNumber = favoriteNumber * favoriteNumber;
                double temperatureFahrenheit = (temperatureCelsius * 9 / 5) + 32;

                
                Console.WriteLine("\n    === ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
                Console.WriteLine();
                Console.WriteLine($"- Привет, {name}!");
                Console.WriteLine($"- Тебе {age} лет.");
                Console.WriteLine($"- В следующем году тебе будет {ageNextYear}.");
                Console.WriteLine();
                Console.WriteLine($"- Ты живешь в городе {city}.");
                Console.WriteLine($"- Твое любимое число: {favoriteNumber} (в квадрате: {squaredNumber})");
                Console.WriteLine();
                Console.WriteLine("- Температура за окном:");
                Console.WriteLine($"- В Цельсиях: {temperatureCelsius}°C");
                Console.WriteLine($"- В Фаренгейтах: {Math.Round(temperatureFahrenheit)}°F");
                Console.WriteLine();
                Console.WriteLine("    === КОНЕЦ ПРОФИЛЯ ==="); 
            }
        }
    }
}
