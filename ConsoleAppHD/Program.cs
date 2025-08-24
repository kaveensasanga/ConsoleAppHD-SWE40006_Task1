using System;
using Utils;

namespace ConsoleAppHD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var sum = MathHelper.AddNumbers(7, 5);
            Console.WriteLine("Hello from WiX Deployment!");
            Console.WriteLine($"7 + 5 = {sum}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
