using System;

class Program
{
    static void Main()
    {
        int[] arr = new int[24];
        Random rand = new Random();

        // Ініціалізація масиву
        Console.WriteLine("Масив:");
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(0, 16); // від 0 до 15 включно
            Console.Write(arr[i] + " ");
        }

        // T0: сума елементів
        int sum = 0;
        foreach (int num in arr)
            sum += num;

        // T1: кількість парних чисел
        int evenCount = 0;
        foreach (int num in arr)
            if (num % 2 == 0)
                evenCount++;

        Console.WriteLine("\nСума елементів: " + sum);
        Console.WriteLine("Кількість парних чисел: " + evenCount);
    }
}
