class zadanie7
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        List<int> evenNumbers = Filter(numbers, n => n % 2 == 0);
        Console.WriteLine("Чётные числа: " + string.Join(", ", evenNumbers));

        List<int> moreThanFive = Filter(numbers, n => n > 5);
        Console.WriteLine("Числа больше 5: " + string.Join(", ", moreThanFive));
    }

    static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> result = new List<int>();

        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }

        return result;
    }
}

