using System.Threading.Channels;

namespace filecreate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjutab faili läbi konsooli");

            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "WriteTofile.txt");
            string input = Console.ReadLine();

            File.WriteAllText(filePath, input);

            Console.WriteLine("Fail salvestatud: " + filePath);
        }
    }
}