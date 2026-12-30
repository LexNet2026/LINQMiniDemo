namespace LINQMiniDemo;

internal class Program
{
    static void Main(string[] args)
    {
        List<Person> persons = GetPersons();

        //Delegates and Lambda
        persons.ForEach(p => Console.WriteLine(p));
        persons.ForEach(Console.WriteLine);
        persons.ForEach((p) => Print(p));
        persons.ForEach(Print);

        //Linq
        var personsOver30 = persons.CustomWhere(p => p.Age > 30 && p.Name.Length > 10);

        var personsOver302 = persons.Where(p => p.Age > 30);

        persons.Where(p => p.Age > 30).ToList().ForEach(Console.WriteLine);

        IEnumerable<int> ages = persons.Where(Over30)
                          .Select(p => p.Age);


        var selecteds = persons.Where(Over30)
                          .Select(p => new
                          {
                              Name = p.Name,
                              NamesLength = p.Name.Length
                          });

        var selecteds2 = persons.Where(Over30)
                          .Select(p => new PersonDto
                          {
                              Name = p.Name,
                              NamesLength = p.Name.Length
                          });


        Person? firstNisse = persons.FirstOrDefault(p => p.Name == "Nisse");












    }

    private static bool Over30(Person p)
    {
        return p.Age > 30;
    }

    private static void Print(Person p)
    {
        Console.WriteLine(p);
    }

    private static List<Person> GetPersons()
    {
        return new List<Person>
                {
                new("Nisse", 20),
                new("Nisse", 21),
                new("Nisse", 22),
                new("Nisse", 23),
                new("Nisse", 24),
                new("Nisse", 24),
                new("Nisse", 26),
                new("Pelle" ,65),
                new("Pelle" ,60),
                new("Pelle" ,62),
                new("Olle" , 66),
                new("Sara" , 54),
                new("Ida" ,  36),
                new("Fia",   45),
                new("Lisa",   45),
                new("Sophia-Magdalena", 32),
            };
    }
}
