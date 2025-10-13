namespace Lab8_Zastavnaya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Person person = new();
            //Console.WriteLine(person.Name);
            //person.Name = "Student";
            //Console.WriteLine(person.Name);
            //person.Age = 18;
            //person.Age = 200;
            //Console.WriteLine(person.Age);
            //person.Age = -15;

            //Product apple = new() { Name = "Apple", Price = 10m, Quantity = 5 };
            //Product banana = new() { Name = "Banana", Price = 20m, Quantity = -2 };
            //Console.WriteLine($"{apple.Name} x {apple.Quantity} = {apple.TotalPrice}");
            //Console.WriteLine($"{banana.Name} x {banana.Quantity} = {banana.TotalPrice}");

            //Hero hero = new("Riven", 120);
            //Console.WriteLine($"{hero.Name}, level: {hero.Level}, mana: {hero.Mana}, status: {hero.Status}");
            //hero.TakeDamage(50);
            //hero.Heal(30);
            //hero.TakeDamage(250);
            //hero.Heal(30);

            //Person3 anton = new();
            //anton.name = "Anton";
            //Person3 denis = anton;
            //denis.name = "Denis";
            //Console.WriteLine(anton.name);
            //Console.WriteLine(denis.name);

            //int a = 5;
            //int b = a;
            //b = 10;
            //Console.WriteLine(a);
            //Console.WriteLine(b);

            Calculate(5);

        }
        static void Calculate(int t)
        {
            object x = 6;
            int y = 7;
            int z = y + t;
        }
    }
    
    struct Person2 {
        public string name;
    }
    class Person3 {
        public string name;
    }
}
