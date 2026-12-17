namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        string _input = "necopico";
        int _count = 1;
        
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<string> seznam = new List<string>();
        
        while(_input != "")
        {
            _input = Console.ReadLine();
            seznam.Add(_input);
        }
        
        foreach (var darky in seznam)
        {
            Console.WriteLine($"{_count} {darky}");
            _count++;
        }
    }
}