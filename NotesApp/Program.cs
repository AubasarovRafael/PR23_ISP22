using System;
using System.Collections.Generic;
namespace NotesApp
{
    class Program
    {
        static List<string> notes = new List<string>();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== ЗАМЕТКИ ===");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод.");
                        break;
                }
            }
        }
    }
}