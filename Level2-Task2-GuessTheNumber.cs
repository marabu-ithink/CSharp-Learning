using System;

namespace Level2_Task2_GuessTheNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int number = random.Next(1, 101);
            int userNumber = 0;
            bool isGuessed = false;
            Console.WriteLine("Было загадано число, попробуйте его угадать: ");
            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine($"Попытка {i + 1}/7. Введите число: ");
                userNumber = int.Parse(Console.ReadLine() ?? "0");
                if (userNumber == number)
                {
                    Console.WriteLine("Победа!");
                    isGuessed = true;
                    break;
                }
                else if (userNumber < number)
                {
                    Console.WriteLine("Загаданное число БОЛЬШЕ");
                }
                else if (userNumber > number)
                {
                    Console.WriteLine("Загаданное число МЕНЬШЕ");
                }
            }
            if (!isGuessed)
            {
                Console.WriteLine($"Попытки кончились! Было загадано число {number}");
            }
        }
    } 
}
