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
                Console.WriteLine("2. Показать все заметки");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    AddNote();
                else if (choice == "2")
                    ViewNotes();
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

        static void ViewNotes()
        {
            Console.WriteLine("\n--- Список заметок ---");
            if (notes.Count == 0)
            {
                Console.WriteLine("Заметок пока нет.");
                return;
            }
            for (int i = 0; i < notes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {notes[i]}");
            }
        }
    }
}
