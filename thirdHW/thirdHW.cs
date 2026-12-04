namespace All
{

    class Shop
    {
        private string name;
        private string address;
        private string description;
        private string phone;
        private string email;

        public void InputData()
        {
            Console.Write("Введіть назву магазину: ");
            name = Console.ReadLine();

            Console.Write("Введіть адресу магазину: ");
            address = Console.ReadLine();

            Console.Write("Введіть опис профілю магазину: ");
            description = Console.ReadLine();

            Console.Write("Введіть контактний телефон: ");
            phone = Console.ReadLine();

            Console.Write("Введіть контактний email: ");
            email = Console.ReadLine();
        }

        public void PrintData()
        {
            Console.WriteLine("Назва магазину: " + name);
            Console.WriteLine("Адреса: " + address);
            Console.WriteLine("Опис профілю: " + description);
            Console.WriteLine("Контактний телефон: " + phone);
            Console.WriteLine("Контактний email: " + email);
        }

        public string GetName()
        {
            return name;
        }

        public void SetName(string newName)
        {
            name = newName;
        }

        public string GetAddress()
        {
            return address;
        }

        public void SetAddress(string newAddress)
        {
            address = newAddress;
        }

        public string GetDescription()
        {
            return description;
        }

        public void SetDescription(string newDescription)
        {
            description = newDescription;
        }

        public string GetPhone()
        {
            return phone;
        }

        public void SetPhone(string newPhone)
        {
            phone = newPhone;
        }

        public string GetEmail()
        {
            return email;
        }

        public void SetEmail(string newEmail)
        {
            email = newEmail;
        }
    }
    class Magazine
    {
        private string name;
        private int foundingYear;
        private string description;
        private string phone;
        private string email;

        public void InputData()
        {
            Console.Write("Введіть назву журналу: ");
            name = Console.ReadLine();

            Console.Write("Введіть рік заснування: ");
            foundingYear = int.Parse(Console.ReadLine());

            Console.Write("Введіть опис журналу: ");
            description = Console.ReadLine();

            Console.Write("Введіть контактний телефон: ");
            phone = Console.ReadLine();

            Console.Write("Введіть контактний email: ");
            email = Console.ReadLine();
        }

        public void PrintData()
        {
            Console.WriteLine("Назва журналу: " + name);
            Console.WriteLine("Рік заснування: " + foundingYear);
            Console.WriteLine("Опис журналу: " + description);
            Console.WriteLine("Контактний телефон: " + phone);
            Console.WriteLine("Контактний email: " + email);
        }

        public string GetName()
        {
            return name;
        }

        public void SetName(string newName)
        {
            name = newName;
        }

        public int GetFoundingYear()
        {
            return foundingYear;
        }

        public void SetFoundingYear(int newYear)
        {
            foundingYear = newYear;
        }

        public string GetDescription()
        {
            return description;
        }

        public void SetDescription(string newDescription)
        {
            description = newDescription;
        }

        public string GetPhone()
        {
            return phone;
        }

        public void SetPhone(string newPhone)
        {
            phone = newPhone;
        }

        public string GetEmail()
        {
            return email;
        }

        public void SetEmail(string newEmail)
        {
            email = newEmail;
        }
    }
    class Website
    {
        private string name;
        private string path;
        private string description;
        private string ipAddress;

        public void InputData()
        {
            Console.Write("Введіть назву сайту: ");
            name = Console.ReadLine();

            Console.Write("Введіть шлях до сайту: ");
            path = Console.ReadLine();

            Console.Write("Введіть опис сайту: ");
            description = Console.ReadLine();

            Console.Write("Введіть IP-адресу сайту: ");
            ipAddress = Console.ReadLine();
        }

        public void PrintData()
        {
            Console.WriteLine("Назва сайту: " + name);
            Console.WriteLine("Шлях до сайту: " + path);
            Console.WriteLine("Опис сайту: " + description);
            Console.WriteLine("IP-адреса сайту: " + ipAddress);
        }

        public string GetName()
        {
            return name;
        }

        public void SetName(string newName)
        {
            name = newName;
        }

        public string GetPath()
        {
            return path;
        }

        public void SetPath(string newPath)
        {
            path = newPath;
        }

        public string GetDescription()
        {
            return description;
        }

        public void SetDescription(string newDescription)
        {
            description = newDescription;
        }

        public string GetIpAddress()
        {
            return ipAddress;
        }

        public void SetIpAddress(string newIpAddress)
        {
            ipAddress = newIpAddress;
        }
    }


    class Reservoir
    {
        private double volume;
        private string material;
        private bool isFull;

        public Reservoir(double volume)
        {
            this.volume = volume;
            material = "Не вказано";
            isFull = false;
        }

        public Reservoir(double volume, string material)
        {
            this.volume = volume;
            this.material = material;
            isFull = false;
        }

        public Reservoir(double volume, string material, bool isFull)
        {
            this.volume = volume;
            this.material = material;
            this.isFull = isFull;
        }

        public void Fill(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Кількість для заповнення має бути більшою за нуль.");
                return;
            }

            if (isFull)
            {
                Console.WriteLine("Резервуар уже заповнений.");
                return;
            }

            if (amount > volume)
            {
                Console.WriteLine("Переповнення! Резервуар заповнений до країв.");
            }
            else
            {
                Console.WriteLine("Резервуар заповнено.");
            }

            isFull = true;
        }

        public void Empty()
        {
            if (!isFull)
            {
                Console.WriteLine("Резервуар уже порожній.");
                return;
            }

            isFull = false;
            Console.WriteLine("Резервуар спустошено.");
        }

        public void PrintInfo()
        {
            Console.WriteLine("Об'єм: " + volume);
            Console.WriteLine("Матеріал: " + material);
            Console.WriteLine("Стан: " + (isFull ? "заповнений" : "порожній"));
        }
    }
    public class Program
    {
        static void PrintSquare(int side, char symbol)
        {
            for (int i = 0; i < side; i++)
            {
                for (int j = 0; j < side; j++)
                {
                    Console.Write(symbol);
                }

                Console.WriteLine();
            }
        }
        public static void Run1()
        {
            Console.Write("Введіть довжину сторони квадрата: ");
            int side = int.Parse(Console.ReadLine());

            Console.Write("Введіть символ: ");
            char symbol = Console.ReadLine()[0];

            PrintSquare(side, symbol);
        }

        static bool IsPalindrome(int number)
        {
            if (number < 0)
            {
                return false;
            }

            int originalNumber = number;
            int reversedNumber = 0;

            while (number > 0)
            {
                int digit = number % 10;
                reversedNumber = reversedNumber * 10 + digit;
                number /= 10;
            }

            return originalNumber == reversedNumber;
        }
        public static void Run2()
        {
            Console.Write("Введіть число: ");
            int number = int.Parse(Console.ReadLine());

            Console.WriteLine(IsPalindrome(number));
        }

        static void FilterArray(int[] originalArray, int[] filterArray)
        {
            for (int i = 0; i < originalArray.Length; i++)
            {
                bool shouldRemove = false;

                for (int j = 0; j < filterArray.Length; j++)
                {
                    if (originalArray[i] == filterArray[j])
                    {
                        shouldRemove = true;
                        break;
                    }
                }

                if (!shouldRemove)
                {
                    Console.Write(originalArray[i] + " ");
                }
            }

            Console.WriteLine();
        }

        public static void Run3()
        {
            int[] originalArray = { 1, 2, 6, -1, 88, 7, 6 };
            int[] filterArray = { 6, 88, 7 };

            FilterArray(originalArray, filterArray);
        }


        public static void Run4()
        {
            Website website = new Website();
            website.InputData();

            Console.WriteLine("\nЩо вивести?\n1 — усі дані\n2 — назву сайту\n3 — шлях до сайту\n4 — опис сайту\n5 — IP-адресу сайту\nВаш вибір:");
            Console.Write("Ваш вибір: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    website.PrintData();
                    break;

                case 2:
                    Console.WriteLine("Назва сайту: " + website.GetName());
                    break;

                case 3:
                    Console.WriteLine("Шлях до сайту: " + website.GetPath());
                    break;

                case 4:
                    Console.WriteLine("Опис сайту: " + website.GetDescription());
                    break;

                case 5:
                    Console.WriteLine("IP-адреса сайту: " + website.GetIpAddress());
                    break;

                default:
                    Console.WriteLine("Такого пункту немає.");
                    break;
            }
        }

        public static void Run5()
        {
            Magazine magazine = new Magazine();
            magazine.InputData();

            Console.WriteLine("\nЩо вивести?\n1 — усі дані\n2 — назву журналу\n3 — рік заснування\n4 — опис журналу\n5 — контактний телефон\n6 — контактний email\nВаш вибір:");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    magazine.PrintData();
                    break;

                case 2:
                    Console.WriteLine("Назва журналу: " + magazine.GetName());
                    break;

                case 3:
                    Console.WriteLine("Рік заснування: " + magazine.GetFoundingYear());
                    break;

                case 4:
                    Console.WriteLine("Опис журналу: " + magazine.GetDescription());
                    break;

                case 5:
                    Console.WriteLine("Контактний телефон: " + magazine.GetPhone());
                    break;

                case 6:
                    Console.WriteLine("Контактний email: " + magazine.GetEmail());
                    break;

                default:
                    Console.WriteLine("Такого пункту немає.");
                    break;
            }
        }


        public static void Run6()
        {
            Shop shop = new Shop();
            shop.InputData();

            Console.WriteLine("\nЩо вивести?\n1 — усі дані\n2 — назву магазину\n3 — адресу\n4 — опис профілю\n5 — контактний телефон\n6 — контактний email\nВаш вибір:");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    shop.PrintData();
                    break;

                case 2:
                    Console.WriteLine("Назва магазину: " + shop.GetName());
                    break;

                case 3:
                    Console.WriteLine("Адреса: " + shop.GetAddress());
                    break;

                case 4:
                    Console.WriteLine("Опис профілю: " + shop.GetDescription());
                    break;

                case 5:
                    Console.WriteLine("Контактний телефон: " + shop.GetPhone());
                    break;

                case 6:
                    Console.WriteLine("Контактний email: " + shop.GetEmail());
                    break;

                default:
                    Console.WriteLine("Такого пункту немає.");
                    break;
            }
        }

        public static void Run7()
        {
            Console.Write("Введіть об'єм резервуара: ");
            double volume = double.Parse(Console.ReadLine());

            Console.Write("Введіть матеріал резервуара: ");
            string material = Console.ReadLine();

            Console.Write("Резервуар заповнений? (так/ні): ");
            string answer = Console.ReadLine().ToLower();

            bool isFull = answer == "так";

            Reservoir reservoir = new Reservoir(volume, material, isFull);

            Console.WriteLine("\n1 — заповнити резервуар\n2 — спустошити резервуар\n3 — показати інформацію\nВаш вибір:");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Скільки літрів залити? ");
                    double amount = double.Parse(Console.ReadLine());
                    reservoir.Fill(amount);
                    break;

                case 2:
                    reservoir.Empty();
                    break;

                case 3:
                    reservoir.PrintInfo();
                    break;

                default:
                    Console.WriteLine("Такого пункту немає.");
                    break;
            }
        }


    }


    
}

namespace Main
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // All.Program.Run1();
            // All.Program.Run2();
            // All.Program.Run3();
            // All.Program.Run4();
            // All.Program.Run5();
            // All.Program.Run6();
            All.Program.Run7();
        }
    }
}