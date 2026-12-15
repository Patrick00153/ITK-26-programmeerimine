namespace kontrolltöö
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("valige funktsioon; püramiid, ristkülik, ruut, trapets");
            string valik = Console.ReadLine();
            if (valik == "püramiid")
            {
                Console.WriteLine("Loome tärnidest püramiidi: \n");
                Console.WriteLine("-----------------------------");
                Console.WriteLine("Sisesta suurus: ");

                int i, j, n;

                n = Convert.ToInt32(Console.ReadLine());

                for (i = 0; i <= n; i++)
                {
                    for (j = 1; j < n - i; j++)
                    {
                        Console.Write(" ");
                    }
                    for (j = 1; j <= 2 * i - 1; j++)
                    {
                        Console.Write("*");
                    }
                    Console.Write("\n");
                }
            }
            else if (valik == "ristkülik")
            {
                Console.WriteLine("Loome tärnidest ristküliku:");
                Console.WriteLine("-----------------------------");

                Console.WriteLine("mis on laius?");
                int a = int.Parse(Console.ReadLine());

                Console.WriteLine("mis on kõrgus?");
                int b = int.Parse(Console.ReadLine());

                for (int l = 1; l <= b; l++)
                {
                    for (int v = 1; v <= a; v++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            }
            else if (valik == "ruut")
            {
                Console.WriteLine("Loome tärnidest ristküliku:");
                Console.WriteLine("-----------------------------");

                Console.WriteLine("mis on ruudu külje?");
                int f = int.Parse(Console.ReadLine());

                    for (int l = 1; l <= f; l++)
                    {
                        for (int v = 1; v <= f; v++)
                        {
                            Console.Write("*");
                        }
                        Console.WriteLine();
                    }
            }
            else if (valik == "trapets")
            {
                Console.WriteLine("saame trapetsi andmed:");
                Console.WriteLine("-----------------------------");

                Console.WriteLine("mis on alus a?");
                int a = int.Parse(Console.ReadLine());

                Console.WriteLine("mis on alus b?");
                int b = int.Parse(Console.ReadLine());

                Console.WriteLine("mis on kõrkus c?");
                int c = int.Parse(Console.ReadLine());

                Console.WriteLine("mis on nurk d?");
                int d = int.Parse(Console.ReadLine());

                int ümbermõõt = a + b + c + d;

                Console.WriteLine("ümbermõõt võrdub: " + ümbermõõt);

                int pindala = (a + b) * c;

                Console.WriteLine("pindala võrdub: " + pindala);
            }
            else
            {
                Console.WriteLine("sellist funktsiooni pole!");
            }
        }
    }
}