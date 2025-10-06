using System.Net.Http.Headers;

class Hero { 
    public string Name { get; set; }
    public int Level { get; set; }
    public int Mana { get; set; }
    private int _health;
    private int _maxHealth;
    public Hero(string name, int maxHealth) {
        Name = name;
        _maxHealth = maxHealth;
        Mana = 100;
        Level = 1;
    }
    public int Health
    {
        get { return _health; }
        set {
            if (value < 0)
                _health = 0;
            else if (value > _maxHealth)
                _health = _maxHealth;
            else _health = value;
        }
    }
    public string Status => (_health > 0) ? "Жив" : "Погиб";
    public void TakeDamage(int damage) { 
        if(_health <=0)
        {
            Console.WriteLine($"{Name} погиб");
            return;
        }
        Health -= damage;
        Console.WriteLine($"{Name} получил {damage} урона. НР: {Health}. Статус:{Status}");
        if (_health <= 0)
        {
            Console.WriteLine($"{Name} погиб");
        }
    }
    public void Heal(int amount) {
        if (_health <= 0)
        {
            Console.WriteLine($"{Name} погиб, лечить поздно");
            return;
        }
        Health += amount;
        Console.WriteLine($"{Name} исцелён на {amount} НР. Статус: {Status}");
    }
}
   