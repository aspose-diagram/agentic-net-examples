using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Create a date value in ISO 8601 format (UTC)
            DateTime isoDate = DateTime.UtcNow;

            // Add a custom property with the date value
            CustomProp customProp = new CustomProp();
            customProp.Name = "ISODate";
            customProp.PropType = PropType.Date;
            customProp.CustomValue.ValueDate = isoDate;
            diagram.DocumentProps.CustomProps.Add(customProp);

            // Verify that the property was added and stored correctly
            var storedProp = diagram.DocumentProps.CustomProps.FirstOrDefault(p => p.Name == "ISODate");
            if (storedProp == null)
            {
                Console.Error.WriteLine("Failed to retrieve the added custom property.");
                return;
            }

            // Compare the stored date with the original date
            if (storedProp.CustomValue.ValueDate == isoDate)
            {
                Console.WriteLine($"Custom property stored correctly: {storedProp.Name} = {storedProp.CustomValue.ValueDate:O}");
            }
            else
            {
                Console.Error.WriteLine("Stored date does not match the original value.");
                Console.Error.WriteLine($"Original: {isoDate:O}, Stored: {storedProp.CustomValue.ValueDate:O}");
                return;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}