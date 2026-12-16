namespace filewordreader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "luuletus.txt");

            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    int count = 0;
                    while (sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        count++;
                        Console.WriteLine(count + ". " + line);
                    }
                    Console.WriteLine();
                    Console.WriteLine("Ridu kokku: " + count);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saanud lugeda:");
                Console.WriteLine(e.Message);
            }
        }
    }
}