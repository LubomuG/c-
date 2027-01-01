Console.OutputEncoding = System.Text.Encoding.UTF8;

int[] numbers = { 5, 2, 8, 5, 1, 9, 2, 4, 7, 5 };
Array array = new Array(numbers);
Console.Write("Масив: ");
array.Show();


Console.WriteLine("\nЗавдання 1");
Console.WriteLine("Менших ніж 5: " + array.Less(5));
Console.WriteLine("Більших ніж 5: " + array.Greater(5));


Console.WriteLine("\nЗавдання 2");
Console.Write("Парні: ");
array.ShowEven();
Console.Write("Непарні: ");
array.ShowOdd();


Console.WriteLine("\nЗавдання 3");
Console.WriteLine("Унікальних значень: " + array.CountDistinct());
Console.WriteLine("Рівних 5: " + array.EqualToValue(5));


Console.WriteLine("\nЗавдання 4");
IRemoteControl[] devices = { new TV(), new Radio() };
foreach (IRemoteControl device in devices)
{
    device.SetChannel(3);
    device.TurnOn();
    device.SetChannel(7);
    device.TurnOff();
}

Console.WriteLine("\nЗавдання 5");
string[] passwords = { "qwerty", "Qwerty123" };
foreach (string password in passwords)
{
    IValidator validator = new PasswordValidator(password);
    Console.WriteLine("Пароль " + password + ": " + (validator.Validate() ? "правильний" : "неправильний"));
}

string[] emails = { "student.gmail.com", "student@gmail.com" };
foreach (string email in emails)
{
    IValidator validator = new EmailValidator(email);
    Console.WriteLine("Пошта " + email + ": " + (validator.Validate() ? "правильна" : "неправильна"));
}

interface ICalc
{
    int Less(int valueToCompare);
    int Greater(int valueToCompare);
}

interface IOutput2
{
    void ShowEven();
    void ShowOdd();
}

interface ICalc2
{
    int CountDistinct();
    int EqualToValue(int valueToCompare);
}

interface IRemoteControl
{
    void TurnOn();
    void TurnOff();
    void SetChannel(int channel);
}

interface IValidator
{
    bool Validate();
}

class Array : ICalc, IOutput2, ICalc2
{
    private int[] arr;

    public Array(int[] arr)
    {
        this.arr = arr;
    }

    public void Show()
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }

    public int Less(int valueToCompare)
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < valueToCompare)
            {
                count++;
            }
        }
        return count;
    }

    public int Greater(int valueToCompare)
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > valueToCompare)
            {
                count++;
            }
        }
        return count;
    }

    public void ShowEven()
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 == 0)
            {
                Console.Write(arr[i] + " ");
            }
        }
        Console.WriteLine();
    }

    public void ShowOdd()
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 != 0)
            {
                Console.Write(arr[i] + " ");
            }
        }
        Console.WriteLine();
    }

    public int CountDistinct()
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            bool found = false;
            for (int j = 0; j < i; j++)
            {
                if (arr[i] == arr[j])
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                count++;
            }
        }
        return count;
    }

    public int EqualToValue(int valueToCompare)
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == valueToCompare)
            {
                count++;
            }
        }
        return count;
    }
}

class TV : IRemoteControl
{
    private bool isOn = false;
    private int channel = 1;

    public void TurnOn()
    {
        isOn = true;
        Console.WriteLine("Телевізор увімкнено");
    }

    public void TurnOff()
    {
        isOn = false;
        Console.WriteLine("Телевізор вимкнено");
    }

    public void SetChannel(int channel)
    {
        if (!isOn)
        {
            Console.WriteLine("Спочатку увімкніть телевізор");
            return;
        }
        if (channel < 1)
        {
            Console.WriteLine("Неправильний номер: " + channel);
            return;
        }
        this.channel = channel;
        Console.WriteLine("Канал телевізора: " + this.channel);
    }
}

class Radio : IRemoteControl
{
    private bool isOn = false;
    private int channel = 1;

    public void TurnOn()
    {
        isOn = true;
        Console.WriteLine("Радіо увімкнено");
    }

    public void TurnOff()
    {
        isOn = false;
        Console.WriteLine("Радіо вимкнено");
    }

    public void SetChannel(int channel)
    {
        if (!isOn)
        {
            Console.WriteLine("Спочатку увімкніть радіо");
            return;
        }
        if (channel < 1)
        {
            Console.WriteLine("Неправильний номер: " + channel);
            return;
        }
        this.channel = channel;
        Console.WriteLine("Радіостанція: " + this.channel);
    }
}

class PasswordValidator : IValidator
{
    private string password;

    public PasswordValidator(string password)
    {
        this.password = password;
    }

    public bool Validate()
    {
        if (password.Length < 8)
        {
            return false;
        }

        bool hasDigit = false;
        bool hasUpper = false;
        bool hasLower = false;
        foreach (char c in password)
        {
            if (char.IsDigit(c)) hasDigit = true;
            if (char.IsUpper(c)) hasUpper = true;
            if (char.IsLower(c)) hasLower = true;
        }
        return hasDigit && hasUpper && hasLower;
    }
}

class EmailValidator : IValidator
{
    private string email;

    public EmailValidator(string email)
    {
        this.email = email;
    }

    public bool Validate()
    {
        if (email.Contains(' '))
        {
            return false;
        }

        string[] parts = email.Split('@');
        if (parts.Length != 2 || parts[0] == "")
        {
            return false;
        }

        string domain = parts[1];
        return domain.Contains('.') && !domain.Contains("..") && !domain.StartsWith('.') && !domain.EndsWith('.');
    }
}
