using System;
using System.Collections.Generic;

namespace First
{
    class First
    {
        public static void Run3()
        {
            var morse = new Dictionary<char, string>
            {
                // Українські літери
                ['А'] = ".-",
                ['Б'] = "-...",
                ['В'] = ".--",
                ['Г'] = "--.",
                ['Ґ'] = "--.",
                ['Д'] = "-..",
                ['Е'] = ".",
                ['Є'] = "..-..",
                ['Ж'] = "...-",
                ['З'] = "--..",
                ['И'] = "-.--",
                ['І'] = "..",
                ['Ї'] = ".---",
                ['Й'] = ".---",
                ['К'] = "-.-",
                ['Л'] = ".-..",
                ['М'] = "--",
                ['Н'] = "-.",
                ['О'] = "---",
                ['П'] = ".--.",
                ['Р'] = ".-.",
                ['С'] = "...",
                ['Т'] = "-",
                ['У'] = "..-",
                ['Ф'] = "..-.",
                ['Х'] = "....",
                ['Ц'] = "-.-.",
                ['Ч'] = "---.",
                ['Ш'] = "----",
                ['Щ'] = "--.-",
                ['Ь'] = "-..-",
                ['Ю'] = "..--",
                ['Я'] = ".-.-",

                // Англійські літери
                ['A'] = ".-",
                ['B'] = "-...",
                ['C'] = "-.-.",
                ['D'] = "-..",
                ['E'] = ".",
                ['F'] = "..-.",
                ['G'] = "--.",
                ['H'] = "....",
                ['I'] = "..",
                ['J'] = ".---",
                ['K'] = "-.-",
                ['L'] = ".-..",
                ['M'] = "--",
                ['N'] = "-.",
                ['O'] = "---",
                ['P'] = ".--.",
                ['Q'] = "--.-",
                ['R'] = ".-.",
                ['S'] = "...",
                ['T'] = "-",
                ['U'] = "..-",
                ['V'] = "...-",
                ['W'] = ".--",
                ['X'] = "-..-",
                ['Y'] = "-.--",
                ['Z'] = "--..",

                // Цифри
                ['0'] = "-----",
                ['1'] = ".----",
                ['2'] = "..---",
                ['3'] = "...--",
                ['4'] = "....-",
                ['5'] = ".....",
                ['6'] = "-....",
                ['7'] = "--...",
                ['8'] = "---..",
                ['9'] = "----."
            };

            Console.WriteLine("Введіть текст:");
            string text = Console.ReadLine() ?? "";

            string result = "";

            foreach (char letter in text)
            {
                if (letter == ' ')
                {
                    result += "/";
                }
                else
                {
                    char upperLetter = char.ToUpper(letter);

                    if (morse.TryGetValue(upperLetter, out string? code))
                    {
                        result += code + " ";
                    }
                }
            }

            Console.WriteLine($"Текст азбукою Морзе: {result}");
        }
        public static void Run4()
        {
            var reverseMorse = new Dictionary<string, char>
            {
                [".-"] = 'А',
                ["-..."] = 'Б',
                [".--"] = 'В',
                ["--."] = 'Г',
                ["-.."] = 'Д',
                ["."] = 'Е',
                ["..-.."] = 'Є',
                ["...-"] = 'Ж',
                ["--.."] = 'З',
                ["-.--"] = 'И',
                [".."] = 'І',
                [".---"] = 'Й',
                ["-.-"] = 'К',
                [".-.."] = 'Л',
                ["--"] = 'М',
                ["-."] = 'Н',
                ["---"] = 'О',
                [".--."] = 'П',
                [".-."] = 'Р',
                ["..."] = 'С',
                ["-"] = 'Т',
                ["..-"] = 'У',
                ["..-."] = 'Ф',
                ["...."] = 'Х',
                ["-.-."] = 'Ц',
                ["---."] = 'Ч',
                ["----"] = 'Ш',
                ["--.-"] = 'Щ',
                ["-..-"] = 'Ь',
                ["..--"] = 'Ю',
                [".-.-"] = 'Я',
                ["-----"] = '0',
                [".----"] = '1',
                ["..---"] = '2',
                ["...--"] = '3',
                ["....-"] = '4',
                ["....."] = '5',
                ["-...."] = '6',
                ["--..."] = '7',
                ["---.."] = '8',
                ["----."] = '9'
            };

            Console.WriteLine("Введіть текст:");
            string text = Console.ReadLine() ?? "";

            string result = "";

            foreach (string code in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (code == "/")
                {
                    result += " ";
                }
                else if (reverseMorse.TryGetValue(code, out char letter))
                {
                    result += letter;
                }
            }

            Console.WriteLine($"Текст азбукою Морзе: {result.ToLower()}");
        }


    }
}

namespace Library.Books
{
    public struct Book
    {
        public string Title;
        public string Author;
        public string Genre;
        public bool IsBorrowed;

        public Book(string title, string author, string genre)
        {
            Title = title;
            Author = author;
            Genre = genre;
            IsBorrowed = false;
        }
    }
}

namespace Library.Members
{
    public struct Member
    {
        public string Name;
        public int TicketNumber;

        public Member(string name, int ticketNumber)
        {
            Name = name;
            TicketNumber = ticketNumber;
        }
    }
}

namespace Library.Operations
{
    using Library.Books;
    using Library.Members;

    public class LibraryManager
    {
        private readonly List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine($"Додано книгу: {book.Title}");
        }

        public void ShowBooks()
        {
            Console.WriteLine("\nКниги в бібліотеці:");

            foreach (Book book in books)
            {
                string status = book.IsBorrowed ? "видана" : "доступна";
                Console.WriteLine(
                    $"«{book.Title}», автор: {book.Author}, жанр: {book.Genre}, статус: {status}");
            }
        }

        public void BorrowBook(string title, Member member)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    if (books[i].IsBorrowed)
                    {
                        Console.WriteLine($"Книга «{books[i].Title}» вже видана.");
                        return;
                    }

                    Book book = books[i];
                    book.IsBorrowed = true;
                    books[i] = book;

                    Console.WriteLine(
                        $"{member.Name} (квиток №{member.TicketNumber}) взяв(-ла) книгу «{book.Title}».");
                    return;
                }
            }

            Console.WriteLine($"Книгу «{title}» не знайдено.");
        }

        public void ReturnBook(string title, Member member)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    if (!books[i].IsBorrowed)
                    {
                        Console.WriteLine($"Книга «{books[i].Title}» уже є в бібліотеці.");
                        return;
                    }

                    Book book = books[i];
                    book.IsBorrowed = false;
                    books[i] = book;

                    Console.WriteLine(
                        $"{member.Name} (квиток №{member.TicketNumber}) повернув(-ла) книгу «{book.Title}».");
                    return;
                }
            }

            Console.WriteLine($"Книгу «{title}» не знайдено.");
        }
    }
}

namespace Library
{
    using Library.Books;
    using Library.Members;
    using Library.Operations;

    public class Program
    {
        public static void Run5()
        {
            LibraryManager library = new LibraryManager();

            Book book1 = new Book("Кобзар", "Тарас Шевченко", "Поезія");
            Book book2 = new Book("Лісова пісня", "Леся Українка", "Драма");

            Member member = new Member("Олена", 101);

            library.AddBook(book1);
            library.AddBook(book2);

            library.ShowBooks();

            library.BorrowBook("Кобзар", member);
            library.ShowBooks();

            library.ReturnBook("Кобзар", member);
            library.ShowBooks();
        }
    }
}

namespace Todo.Tasks
{
    public enum TaskStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Deferred
    }

    public class TaskItem
    {
        public string Title { get; }
        public string Description { get; }
        public TaskStatus Status { get; private set; }

        public TaskItem(string title, string description)
        {
            Title = title;
            Description = description;
            Status = TaskStatus.NotStarted;
        }

        public void ChangeStatus(TaskStatus newStatus)
        {
            Status = newStatus;
        }

        public override string ToString()
        {
            return $"[{Status}] {Title}: {Description}";
        }
    }
}

namespace Todo.Operations
{
    using Todo.Tasks;

    public class TaskManager
    {
        private readonly List<TaskItem> tasks = new List<TaskItem>();

        public void AddTask(TaskItem task)
        {
            tasks.Add(task);
        }

        public bool ChangeTaskStatus(string title, TaskStatus newStatus)
        {
            foreach (TaskItem task in tasks)
            {
                if (task.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    task.ChangeStatus(newStatus);
                    return true;
                }
            }

            return false;
        }

        public void ShowTasksByStatus(TaskStatus status)
        {
            Console.WriteLine($"\nЗавдання зі статусом {status}:");

            bool found = false;

            foreach (TaskItem task in tasks)
            {
                if (task.Status == status)
                {
                    Console.WriteLine(task);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Таких завдань немає.");
            }
        }
    }
}

namespace Todo
{
    using Todo.Tasks;
    using Todo.Operations;

    public class Program
    {
        public static void Run6()
        {
            TaskManager manager = new TaskManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n1 — Додати завдання");
                Console.WriteLine("2 — Змінити статус");
                Console.WriteLine("3 — Показати завдання за статусом");
                Console.WriteLine("0 — Вийти");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Назва: ");
                        string title = Console.ReadLine() ?? "";

                        Console.Write("Опис: ");
                        string description = Console.ReadLine() ?? "";

                        manager.AddTask(new TaskItem(title, description));
                        Console.WriteLine("Завдання додано.");
                        break;

                    case "2":
                        Console.Write("Назва завдання: ");
                        string taskTitle = Console.ReadLine() ?? "";

                        Console.WriteLine("Статус: 1 — NotStarted, 2 — InProgress, 3 — Completed, 4 — Deferred");
                        string statusChoice = Console.ReadLine() ?? "";

                        TaskStatus newStatus;
                        switch (statusChoice)
                        {
                            case "1":
                                newStatus = TaskStatus.NotStarted;
                                break;
                            case "2":
                                newStatus = TaskStatus.InProgress;
                                break;
                            case "3":
                                newStatus = TaskStatus.Completed;
                                break;
                            case "4":
                                newStatus = TaskStatus.Deferred;
                                break;
                            default:
                                Console.WriteLine("Невідомий статус.");
                                break;
                        }

                        if (Enum.TryParse(statusChoice, out newStatus))
                        {
                            manager.ChangeTaskStatus(taskTitle, newStatus);
                        }
                        break;

                    case "3":
                        Console.WriteLine("Статус: 1 — NotStarted, 2 — InProgress, 3 — Completed, 4 — Deferred");
                        string filterChoice = Console.ReadLine() ?? "";

                        if (int.TryParse(filterChoice, out int number) &&
                            number >= 1 && number <= 4)
                        {
                            TaskStatus filterStatus = (TaskStatus)(number - 1);
                            manager.ShowTasksByStatus(filterStatus);
                        }
                        else
                        {
                            Console.WriteLine("Невідомий статус.");
                        }
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Невідомий пункт меню.");
                        break;
                }
            }
        }
    }
}

namespace Main
{
    class Program
    {
        public static void Main(string[] args)
        {
            // First.First.Run3();
            // First.First.Run4();
            Library.Program.Run5();
            // Todo.Program.Run6();
        }
    }
}