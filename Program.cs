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
                Console.WriteLine("3. Удалить заметку");
                Console.WriteLine("4. Поиск по заметкам");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    AddNote();
                else if (choice == "2")
                    ViewNotes();
                else if (choice == "3")
                    DeleteNote();
                else if (choice == "4")
                    SearchNotes();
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

        static void DeleteNote()
        {
            ViewNotes();
            if (notes.Count == 0) return;
            Console.Write("Введите номер заметки для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= notes.Count)
            {
                notes.RemoveAt(index - 1);
                Console.WriteLine("Заметка удалена.");
            }
            else
            {
                Console.WriteLine("Неверный номер.");
            }
        }

        static void SearchNotes()
        {
            Console.Write("Введите слово для поиска: ");
            string query = Console.ReadLine();
            Console.WriteLine("\n--- Результаты поиска ---");
            bool found = false;
            foreach (var note in notes)
            {
                if (note.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"- {note}");
                    found = true;
                }
            }
            if (!found)
                Console.WriteLine("Совпадений не найдено.");
        }
    }
}
ОШИБКА СБОРКИ git pull origin main!
