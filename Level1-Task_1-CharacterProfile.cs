using System;
namespace FirstSteps
{
    internal class Program
    {
    private static void Main(string[] args)
    {
        Console.WriteLine("Как зовут вашего персонажа?");
        string name = Console.ReadLine() ?? "Безымянный";
        Console.WriteLine("Какой класс вашего персонажа?");
        string classOfCharacter = Console.ReadLine() ?? "Новичок";
        Console.WriteLine("Какой начальный уровень у вашего персонажа?");
        string characterLevel = int.Parse(Console.ReadLine() ?? "1");
        Console.WriteLine($"Создан персонаж -> Имя: {name} | Класс: {characterClass} | Уровень: {characterLevel}");
        }
    }

}