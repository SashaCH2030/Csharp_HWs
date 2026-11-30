//public class Monster
//{
//    public string Name;
//    public int HP;

//    public event Action<string>? Died;

//    public Monster(string name, int hp)
//    {
//        Name = name;
//        HP = hp;
//    }

//    public void TakeDamage(int damage)
//    {
//        if (HP <= 0)
//            return;

//        HP = Math.Max(0, HP - damage);
//        Console.WriteLine($"{Name} получил {damage} урона. Осталось здоровья: {HP}");

//        if (HP == 0)
//        {
//            Died?.Invoke(Name);
//        }
//    }
//}

//class zadanie6
//{
//    static void Main()
//    {
//        Monster goblin = new Monster("Гоблин", 30);
//        Console.WriteLine($"У гоблина {goblin.HP} HP");

//        goblin.Died += LogDeath;
//        goblin.Died += GiveExperience;

//        goblin.TakeDamage(15);
//        goblin.TakeDamage(20); // сработают оба подписчика


//        goblin.TakeDamage(10); // событие не повторится
//    }

//    static void LogDeath(string monsterName)
//    {
//        Console.WriteLine($"[Лог] Монстр {monsterName} убит");
//    }

//    static void GiveExperience(string monsterName)
//    {
//        Console.WriteLine($"[Опыт] +50 за {monsterName}");
//    }
//}