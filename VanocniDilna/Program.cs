namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        int _count = 1;
        int _pocet = 0;
        
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<string> seznam = new List<string>();

        string _input = "nevim";
        while(_input != "")
        {
            _input = Console.ReadLine();
            seznam.Add(_input);
        }

        seznam.Remove(seznam[seznam.Count - 1]);
        foreach (var darky in seznam)
        {
            Console.WriteLine($"{_count} {darky}");
            _count++;
            _pocet++;
        }

        Console.WriteLine($"pocet darku: {_pocet}");
        Console.ReadLine();
    }
}