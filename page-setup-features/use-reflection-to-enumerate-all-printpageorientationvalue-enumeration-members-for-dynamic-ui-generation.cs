using System;
using System.IO;
using System.Reflection;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Use reflection to list all members of the PrintPageOrientationValue enum.
        try
        {
            Type enumType = typeof(PrintPageOrientationValue);
            string[] memberNames = Enum.GetNames(enumType);

            Console.WriteLine("PrintPageOrientationValue members:");
            foreach (string name in memberNames)
            {
                Console.WriteLine($"- {name}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error enumerating PrintPageOrientationValue members: {ex.Message}");
        }
    }
}