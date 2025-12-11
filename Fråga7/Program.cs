using System;
namespace fråga7

{
    class program
    {
        static void Main(string[] args)
        {
            int x = 0;
            while (x >= 0)
            {
                Console.WriteLine("skriv ett positiv tal (negataiv tal avsutar programmen)");
                x = int.Parse(Console.ReadLine());  
            }
            Console.WriteLine("Avsutade programm");
        }

    }
}

