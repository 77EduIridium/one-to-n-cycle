using System;

class Program
{
    /// <summary>
    /// Программа, которая запрашивает у пользователя число N,
    /// затем выводит все числа от 1 до N и их сумму.
    /// </summary>
    static void Main()
    {
        Console.Write("Enter a number N: ");

        int N = int.Parse(Console.ReadLine()); // считываем число N, введенное пользователем
        int sum = 0; // общая сумма чисел от 1 до N

        Console.Write("\n"); // добавляем пустую строку для лучшей читаемости вывода

        for (int i = 1; i <= N; i++) // цикл от 1 до N включительно
        {
            Console.WriteLine(i);
            sum += i; // добавляем текущее число i к общей сумме
        }

        Console.WriteLine($"Sum = {sum}"); // результат: выводим общую сумму
    }
}