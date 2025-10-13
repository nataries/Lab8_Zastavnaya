class Car {
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    public void PrintInfo() => Console.WriteLine($"Бренд: {Brand}, модель: {Model}, год выпуска: {Year} , пробег: {Mileage} км");
}
