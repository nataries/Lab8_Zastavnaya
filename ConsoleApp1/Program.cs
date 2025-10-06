using Base;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Student student= new("Anton");
            //Company company = new("Microsoft");
            var p1 = new Point2D(10, 20);
            var p2 = new Point2D(13, 24);
            Console.WriteLine($"{p1.DistanceTo(p2):F2}");
        }
    }
    public struct Point2D {
        public int X;
        public int Y;
    public Point2D(int x, int y)
        {
            X = x;
            Y = y;
        }
        public double DistanceTo(Point2D other) {
            int dx = X - other.X;
            int dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
