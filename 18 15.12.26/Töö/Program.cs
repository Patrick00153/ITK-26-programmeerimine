namespace Töö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1-Püramiid");
            Console.WriteLine("2-ristkülik");
            Console.WriteLine("3-ruut");
            Console.WriteLine("4-trapets");
            int valik = int.Parse(Console.ReadLine());

            string Valik = Console.ReadLine();

            if (valik == 1)
            {
                Püramiid();
            }
            else if (valik == 2)
            {
                Ristkülik();
            }
            else if (valik == 3)
            {
                Ruut();
            }
            else if (valik == 4)
            {
                Trapets();
            }
            else
            {
                Console.WriteLine("vale valik");

            }
            static void Püramiid()
            {
                Console.Write("Sisesta kõrgus: ");
                int h = int.Parse(Console.ReadLine());

                for (int i = 1; i <= h; i++)
                {
                    Console.WriteLine(new string(' ', h - i) + new string('*', 2 * i - 1));
                }

                Console.Write("Sisesta a: ");
                int a = int.Parse(Console.ReadLine());
                Console.Write("Sisesta b: ");
                int b = int.Parse(Console.ReadLine());
                Console.Write("Sisesta c: ");
                int c = int.Parse(Console.ReadLine());

                Console.WriteLine("Ümbermõõt: " + (a + b + c));
                Console.WriteLine("Täispindala: " + (a * a + 2 * a * h));
            }

            static void Ristkülik()
            {
                Console.Write("Sisesta laius: ");
                int a = int.Parse(Console.ReadLine());
                Console.Write("Sisesta kõrgus: ");
                int b = int.Parse(Console.ReadLine());

                for (int i = 0; i < b; i++)
                {
                    Console.WriteLine(new string('*', a));
                }

                Console.WriteLine("Pindala: " + (a * b));
                Console.WriteLine("Ümbermõõt: " + (2 * (a + b)));
            }

            static void Ruut()
            {
                Console.Write("Sisesta külg: ");
                int a = int.Parse(Console.ReadLine());

                for (int i = 0; i < a; i++)
                {
                    Console.WriteLine(new string('*', a));
                }

                Console.WriteLine("Pindala: " + (a * a));
                Console.WriteLine("Ümbermõõt: " + (4 * a));
            }
        }

        private static void Püramiid()
        {
            throw new NotImplementedException();
        }

        private static void Ristkülik()
        {
            throw new NotImplementedException();
        }

        private static void Trapets()
        {
            throw new NotImplementedException();
        }
    }
}