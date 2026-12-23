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
                Console.WriteLine("1. Добавить заметку");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    AddNote();
                else if (choice == "0")
                    break;
            }
        }

        static void AddNote()
        {
            Console.Write("Введите текст заметки: ");
            string text = Console.ReadLine();
            notes.Add(text);
            Console.WriteLine("Заметка добавлена.");
        }
    }
}
