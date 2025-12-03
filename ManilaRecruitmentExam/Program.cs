using ManilaRecruitmentExam;

public class Program
{
    public static void Main(string[] args)
    {
        // The C# object definition string input
        string csharpInput = @"public class PersonDto
        {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public long? DriverLicenceNumber { get; set; }
        public List<Address> Addresses { get; set; }
        public class Address
        {
        public int StreetNumber { get; set; }
        public string StreetName { get; set; }
        public string Suburb { get; set; }
        public int PostCode { get; set; }
        }
        }";

        Console.WriteLine("--- C# Input Definition ---");
        Console.WriteLine(csharpInput);

        // Perform the conversion using the dedicated utility class
        string typescriptOutput = ScriptConverter.Convert(csharpInput);

        Console.WriteLine("\n--- TypeScript Output Interface ---");
        Console.WriteLine(typescriptOutput);
        Console.ReadKey();
    }
}

