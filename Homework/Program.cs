using MyApp.Models;
using System.Drawing;
namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Car car1 = new Car() { Brand = "Toyota", Model = "Prius", Year = 2019, Mileage = 120000 };
            //Car car2 = new Car() { Brand = "Mazda", Model = "CX-5", Year = 2021, Mileage = 50000 };
            //car1.PrintInfo();
            //car2.PrintInfo();

            //User user1 = new User() { Name = "Nataliya Zastavnaya", Email = "natazastavnaya@yandex.ru", IsActive = true };
            //Console.WriteLine($"Имя: {user1.Name}, почта: {user1.Email}, активен: {user1.IsActive}");

            //ValueChecker check1 = new ValueChecker();
            //check1.CheckType(27);
            //check1.CheckType("Hello");
            //check1.CheckType(false);

            global::System.Console.WriteLine("Hello, friend!"); //ошибка возникает из-за того, что новый класс System создает конфликт имен с имеющимся уже классом System

            Rectangle rectangle = new Rectangle(20, 15, new Point(10, 10));
            Point p1 = new Point(15, 15);
            Point p2 = new Point(5, 5);

            Console.WriteLine($"Прямоугольник: позиция ({rectangle.Position.x} {rectangle.Position.y}), ширина {rectangle.Width}, высота {rectangle.Height}");
            Console.WriteLine($"Площадь: {rectangle.CalculateArea()}");
            Console.WriteLine($"Периметр: {rectangle.CalculatePerimeter()}");
            Console.WriteLine();
            Console.WriteLine($"Точка ({p1.x} , {p1.y}) внутри прямоугольника: {rectangle.ContainsPoint(p1)}");
            Console.WriteLine($"Точка ({p2.x} , {p2.y}) внутри прямоугольника: {rectangle.ContainsPoint(p2)}");
        }
    }
    public struct Rectangle {
        public int Width;
        public int Height;
        public Point Position;

        public Rectangle(int Width, int Height, Point Position)
        {
            this.Width = Width;
            this.Height = Height;
            this.Position = Position;
        }
        public int CalculateArea() {
            return Width * Height;
        }
        public int CalculatePerimeter() {
            return 2 * (Width + Height);
        }
        public bool ContainsPoint(Point point) {
            return (point.x >= Position.x) && (point.x <= Position.x + Width) && (point.y >= Position.y) && (point.y <= Position.y + Height);
        }
    }
    public struct Point {
        public int x; public int y;

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
}
