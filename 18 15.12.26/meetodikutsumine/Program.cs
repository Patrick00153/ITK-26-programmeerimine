namespace meetodikutsumine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");

            Console.WriteLine("Vali 1 (for loop) või 2 (while loop):");
            string valik = Console.ReadLine();

            if (valik == "1")
            {
                ForLoop();
            }
            else if (valik == "2")
            {
                WhileLoop();
            }
            else
            {
                Console.WriteLine("Vale valik");
            }
        }

        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast for loop");
            }
        }

        static void WhileLoop()
        {
            int i = 0;
            while (i < 3)
            {
                Console.WriteLine("Tere tulemast while loop");
                i++;
            }
        }
    }
}