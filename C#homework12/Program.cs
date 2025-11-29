namespace C_homework12
{
    public class Pyesa
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }

        public Pyesa()
        {
            Name = "Невідомо";
            Author = "Невідомо";
            Genre = "Невідомо";
            Year = 0;
        }

        public Pyesa(string name, string author, string genre, int year)
        {
            Name = name;
            Author = author;
            Genre = genre;
            Year = year;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"П'єса: {Name}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Жанр: {Genre}");
            Console.WriteLine($"Рік випуску: {Year}");
            Console.WriteLine(new string('-', 40));
        }

        ~Pyesa()
        {
            Console.WriteLine($"Об'єкт п'єси \"{Name}\" було знищено збирачем сміття.");
        }
    }

    class Program
    {
        static void Main()
        {
            Pyesa p1 = new Pyesa("Гамлет", "Вільям Шекспір", "Трагедія", 1603);
            p1.PrintInfo();

            Pyesa p2 = new Pyesa();
            p2.PrintInfo();

            CreateAndDestroy();

            Console.WriteLine("Примусове очищення пам'яті...");
            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("Кінець програми.");
        }

        static void CreateAndDestroy()
        {
            Pyesa temp = new Pyesa("Ревізор", "Микола Гоголь", "Комедія", 1836);
            temp.PrintInfo();
        }
    }
}
