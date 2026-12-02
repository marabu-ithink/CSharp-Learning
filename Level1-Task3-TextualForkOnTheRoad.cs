using System;
namespace FirstSteps3
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Вы стоите перед пещерой. Куда пойдете?");
            Console.WriteLine("1 - Внутрь");
            Console.WriteLine("2 - Обойти стороной");
            string decision = (Console.ReadLine() ?? "").Trim();
            if (decision == "1")
            {
                Console.WriteLine("Вы приняли решение, вам предстоит долгий путь");
            }
            else if (decision == "2")
            {
                Console.WriteLine("Вы приняли решение. Возомжно, вы избежали опасности");
            }
            else
            {
                Console.WriteLine("Вы споткнулись на месте от нерешительности");
            }
        }
    }
}