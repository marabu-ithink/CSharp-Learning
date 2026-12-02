using System;
namespace FirstSteps2
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            int damage = 50;
            Console.WriteLine("Сколько у персонажа очков брони?");
            int playerDefence = int.Parse(Console.ReadLine() ?? "0");
            if (playerDefence >= damage) {
                Console.WriteLine("Броня поглотила весь урон!");
            } else
            {
                int realDamage = damage - playerDefence;
                Console.WriteLine($"Броня пробита! Вы получили {RealRealDamage} урона!");
            }
        }
    }
}