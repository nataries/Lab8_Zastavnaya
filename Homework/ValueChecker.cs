namespace Homework
{
    class ValueChecker
    {
        public void CheckType(object input) {
            if (input is int)
            {
                Console.WriteLine($"Значимый тип (int)");
            }
            else if (input is double)
            {
                Console.WriteLine($"Значимый тип (double)");
            }
            else if (input is bool)
            {
                Console.WriteLine($"Значимый тип (bool)");
            }
            else if (input is string)
            {
                Console.WriteLine($"Ссылочный тип (string)");
            }
            else {
                Console.WriteLine("Тип явно не определен");
            }
        
        }
    }
}
