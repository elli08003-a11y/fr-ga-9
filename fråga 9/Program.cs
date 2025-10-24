using System;
namespace Fråga
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            for (int i = 0; i <= x; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            
        }
    }
}