using System;
namespace FirstSteps21
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            int dummyHp = 100;
            while (dummyHp > 0)
            {
                Random random = new Random();
                int damage = random.Next(10, 26);
                dummyHp -= damage;
                if (dummyHp < 0)
                {
                    dummyHp = 0;
                }
                Console.WriteLine($"Нанесено {damage} урона. У манекена осталось {dummyHp} HP");
            }
            Console.WriteLine("Манекен разрушен!");
        }
    }
}