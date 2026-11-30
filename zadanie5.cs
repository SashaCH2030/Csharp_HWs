//public class Weapon
//{
//    public Func<int, int>? DamageModifier;

//    public int Attack(int Damage)
//    {
//        if (DamageModifier != null)
//        {
//            return DamageModifier(Damage);
//        }

//        return Damage;
//    }
//}

//class zadanie5
//{
//    static void Main()
//    {
//        Weapon weapon = new Weapon();

//        Console.WriteLine($"Базовый урон: {weapon.Attack(10)}"); // Выведет 10

//        weapon.DamageModifier = dmg => dmg * 2;
//        Console.WriteLine($"Удвоенный урон: {weapon.Attack(10)}"); // Выведет 20

//        weapon.DamageModifier = dmg => dmg + 5;
//        Console.WriteLine($"Увеличенный на 5 урон: {weapon.Attack(10)}"); // Выведет 15
//    }
//}
