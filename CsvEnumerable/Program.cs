using System.Globalization;
using CsvHelper;

namespace CsvEnumerable;

class Program
{
    static void Main(string[] args)
    {
        // var records = new List<Person>
        // {
        //     new Person(Guid.NewGuid(), "James", "Bonk", 40),
        //     new Person(Guid.NewGuid(), "Jerald", "Ponk", 35),
        // };
        // using var writer = new StreamWriter("..//..//..//file.csv");
        // using var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture);
        // csvWriter.WriteRecords(records);

        var csvEnumearble = new CsvEnumerable<Person>("..//..//..//file.csv");
        foreach (var el in csvEnumearble)
        {
            Console.WriteLine(el);
        }
    }
}