using System;
using System.Collections.Generic;

namespace Homework
{
    class Device
    {
        protected string name;
        protected string description;
        protected string sound;

        public Device(string name, string description, string sound)
        {
            this.name = name;
            this.description = description;
            this.sound = sound;
        }

        public void Sound()
        {
            Console.WriteLine(sound);
        }

        public void Show()
        {
            Console.WriteLine("Назва пристрою: " + name);
        }

        public void Desc()
        {
            Console.WriteLine("Опис: " + description);
        }
    }

    class Kettle : Device
    {
        public Kettle(string name, string description, string sound)
            : base(name, description, sound)
        {
        }
    }

    class Microwave : Device
    {
        public Microwave(string name, string description, string sound)
            : base(name, description, sound)
        {
        }
    }

    class Car : Device
    {
        public Car(string name, string description, string sound)
            : base(name, description, sound)
        {
        }
    }

    class Steamboat : Device
    {
        public Steamboat(string name, string description, string sound)
            : base(name, description, sound)
        {
        }
    }

    class MusicalInstrument
    {
        protected string name;
        protected string description;
        protected string sound;
        protected string history;

        public MusicalInstrument(string name, string description, string sound, string history)
        {
            this.name = name;
            this.description = description;
            this.sound = sound;
            this.history = history;
        }

        public void Sound()
        {
            Console.WriteLine(sound);
        }

        public void Show()
        {
            Console.WriteLine("Назва інструмента: " + name);
        }

        public void Desc()
        {
            Console.WriteLine("Опис: " + description);
        }

        public void History()
        {
            Console.WriteLine("Історія: " + history);
        }
    }

    class Violin : MusicalInstrument
    {
        public Violin(string name, string description, string sound, string history)
            : base(name, description, sound, history)
        {
        }
    }

    class Trombone : MusicalInstrument
    {
        public Trombone(string name, string description, string sound, string history)
            : base(name, description, sound, history)
        {
        }
    }

    class Ukulele : MusicalInstrument
    {
        public Ukulele(string name, string description, string sound, string history)
            : base(name, description, sound, history)
        {
        }
    }

    class Cello : MusicalInstrument
    {
        public Cello(string name, string description, string sound, string history)
            : base(name, description, sound, history)
        {
        }
    }

    abstract class Worker
    {
        public abstract void Print();
    }

    class President : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Президент: керує компанією.");
        }
    }

    class Security : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Охоронець: відповідає за безпеку.");
        }
    }

    class Manager : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Менеджер: організовує роботу команди.");
        }
    }

    class Engineer : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Інженер: розробляє та обслуговує технічні рішення.");
        }
    }

    class Course
    {
        public string Name;
        public int Duration;

        public Course(string name, int duration)
        {
            Name = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"Курс: {Name}, тривалість: {Duration} год.";
        }
    }

    class OnlineCourse : Course
    {
        public string Platform;

        public OnlineCourse(string name, int duration, string platform)
            : base(name, duration)
        {
            Platform = platform;
        }

        public override string ToString()
        {
            return $"Онлайн-курс: {Name}, тривалість: {Duration} год., платформа: {Platform}.";
        }
    }

    abstract class Product
    {
        protected string name;
        protected int price;

        public Product(string name, int price)
        {
            this.name = name;
            this.price = price;
        }

        public abstract int CalculateDiscount();

        public void Print()
        {
            int discount = CalculateDiscount();

            Console.WriteLine(
                $"{name}: ціна {price} грн, знижка {discount} грн, ціна зі знижкою {price - discount} грн.");
        }
    }

    class Electronics : Product
    {
        public Electronics(string name, int price)
            : base(name, price)
        {
        }

        public override int CalculateDiscount()
        {
            return price * 10 / 100;
        }
    }

    class Furniture : Product
    {
        public Furniture(string name, int price)
            : base(name, price)
        {
        }

        public override int CalculateDiscount()
        {
            return price * 15 / 100;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Device kettle = new Kettle("Чайник", "Електричний пристрій для кип'ятіння води.", "Ш-ш-ш!");

            Device microwave = new Microwave("Мікрохвильовка", "Пристрій для швидкого розігрівання їжі.", "Біп-біп!");

            Device car = new Car("Автомобіль", "Транспортний засіб для перевезення людей.", "Бі-бі!");

            Device steamboat = new Steamboat("Пароплав", "Судно, яке рухається за допомогою пари.", "Ту-ту!");

            kettle.Show();
            kettle.Desc();
            kettle.Sound();

            microwave.Show();
            microwave.Desc();
            microwave.Sound();

            car.Show();
            car.Desc();
            car.Sound();

            steamboat.Show();
            steamboat.Desc();
            steamboat.Sound();

            MusicalInstrument violin = new Violin("Скрипка", "Струнний смичковий музичний інструмент.", "Скрип-скрип!", "Скрипка сформувалася в Європі приблизно у XVI столітті.");

            MusicalInstrument trombone = new Trombone("Тромбон", "Мідний духовий інструмент із кулісою.", "Ту-ру-ру!", "Сучасний тромбон відомий у Європі приблизно з XV століття.");

            MusicalInstrument ukulele = new Ukulele("Укулеле", "Невеликий чотириструнний щипковий інструмент.", "Дзінь-дзінь!", "Укулеле виникло на Гаваях у XIX столітті.");

            MusicalInstrument cello = new Cello("Віолончель", "Струнний смичковий інструмент із низьким звучанням.", "Низький протяжний звук.", "Віолончель з'явилася в Європі приблизно у XVI столітті.");

            violin.Show();
            violin.Desc();
            violin.Sound();
            violin.History();

            trombone.Show();
            trombone.Desc();
            trombone.Sound();
            trombone.History();

            ukulele.Show();
            ukulele.Desc();
            ukulele.Sound();
            ukulele.History();

            cello.Show();
            cello.Desc();
            cello.Sound();
            cello.History();

            List<Worker> workers = new List<Worker>();
            workers.Add(new President());
            workers.Add(new Security());
            workers.Add(new Manager());
            workers.Add(new Engineer());

            foreach (Worker worker in workers)
            {
                worker.Print();
            }

            Course course = new Course("Основи програмування", 40);
            OnlineCourse onlineCourse = new OnlineCourse("Вивчення C#", 30, "Moodle");

            Console.WriteLine(course);
            Console.WriteLine(onlineCourse);

            List<Product> products = new List<Product>();
            products.Add(new Electronics("Навушники", 2000));
            products.Add(new Furniture("Стілець", 3000));

            foreach (Product product in products)
            {
                product.Print();
            }
        }
    }
}