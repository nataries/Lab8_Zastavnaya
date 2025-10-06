namespace Lab8_Zastavnaya
{
    class Person
    {
        private string name = "Undefinded";
        private int age = 1;
        public int Age
        {
            get { return age; }
            set
            {
                if (value < 1 || value > 120)
                    Console.WriteLine("Недопустимый возраст");
                else
                    age = value;
            }
        }

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
    }
}
