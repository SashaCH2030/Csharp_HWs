//public class GameTimer
//{
//    private int seconds;

//    public event Action? TimeUp;

//    public GameTimer(int Sec)
//    {
//        seconds = Sec;
//    }

//    public void Tick()
//    {
//        if (seconds <= 0) // чтобы не уйти в минус, если таймер на нуле
//            return;

//        seconds--;

//        if (seconds == 0)
//        {
//            TimeUp?.Invoke();
//        }
//    }
//}

//class zadanie4
//{
//    static void Main()
//    {
//        GameTimer timer = new GameTimer(3); // Создаём таймер на 3 секунды

//        timer.TimeUp += OnTimeUp;

//        Console.WriteLine("3...");
//        timer.Tick();

//        Console.WriteLine("2...");
//        timer.Tick();

//        Console.WriteLine("1...");
//        timer.Tick(); // Сработает событие
//    }

//    static void OnTimeUp()
//    {
//        Console.WriteLine("Время вышло!");
//    }
//}

