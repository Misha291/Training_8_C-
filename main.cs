using System;

namespace tran8
{
    class Program
    {
        static void Main()
        {
            int max = int.MinValue;

            Console.Write("Сколько чисел ввести ? ");
            int number = int.Parse(Console.ReadLine());

            if (number <= 0)
            {
                Console.WriteLine("Ошибка количество чисел должно быть больше 0");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < number; i++)
            {
                Console.Write("Введите число: ");
                int chislo = int.Parse(Console.ReadLine());

                if (chislo > max)
                {
                    max = chislo;
                }
            }
            Console.WriteLine();

            Console.Write($"Максимальное число: {max}");
            Console.ReadKey();
        }
    }
}
