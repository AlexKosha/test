// See https://aka.ms/new-console-template for more information

using System;
using System.Numerics;
using System.Reflection;

class Program
{
    
    static int MinMeetings()
    {
        Console.Write("Введи три числа (через пробіл): ");
        var parts = Console.ReadLine().Split();
        int[] hedgehogs = parts.Select(int.Parse).ToArray();

        Console.Write("Введи бажаний колір (0 - червоний, 1 - зелений, 2 - синій): ");
        int target = int.Parse(Console.ReadLine());

        int r = hedgehogs[0];
        int g = hedgehogs[1];
        int b = hedgehogs[2];
        // Якщо всі вже одного кольору
        if ((r > 0 && g == 0 && b == 0 && target == 0) ||
        (g > 0 && r == 0 && b == 0 && target == 1) ||
        (b > 0 && r == 0 && g == 0 && target == 2))
            return 0;
        
        // Якщо всі кольори зникли крім одного
        int nonZeroColors = (r > 0 ? 1 : 0) + (g > 0 ? 1 : 0) + (b > 0 ? 1 : 0);
        if (nonZeroColors == 1) return target == (r > 0 ? 0 : g > 0 ? 1 : 2) ? 0 : -1;


        // Перевірка парності   
        if ((r % 2 != g % 2) || (g % 2 != b % 2)) return -1;

        // Якщо можливо, оцінюємо мінімум зустрічей
        // (всі різні кольори можна зрівняти)
        int total = r + g + b;
        int targetCount = hedgehogs[target];  

        return total - targetCount;
    }
static void Main()
    {
        // приклад

        int result = MinMeetings();
        Console.WriteLine(result);
    }
}
