using System;

namespace BluesoftTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Zkracování linků");
            Tests.LinkShortenerTest.Test();

            Console.WriteLine();

            Console.WriteLine("Králičí problém");
            Tests.RabbitProblemTest.Test();

            Console.WriteLine("\nPro zavření stisktni libovolnou klávesu");
            Console.ReadKey();
        }
    }
}
