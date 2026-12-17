namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        string input = "necopico";
        
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<string> seznam = new List<string>();
        
        while(input != "")
        {
            input = Console.ReadLine();
            seznam.Add(input);
        }
        
        foreach (var darky in seznam)
        {
            Console.WriteLine(darky);
        }
    }
}