using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the specified file.
            Diagram diagram = new Diagram(inputPath);

            // Retrieve and sort custom property names.
            List<string> customPropertyNames = GetSortedCustomPropertyNames(diagram);

            // Display the sorted custom property names.
            Console.WriteLine("Custom Property Names:");
            foreach (string name in customPropertyNames)
            {
                Console.WriteLine(name);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves all custom property names from the diagram and returns them sorted alphabetically.
    /// </summary>
    /// <param name="diagram">The loaded Aspose.Diagram Diagram instance.</param>
    /// <returns>A list of custom property names sorted in ascending order.</returns>
    private static List<string> GetSortedCustomPropertyNames(Diagram diagram)
    {
        // Collect property names from the document's custom properties collection.
        List<string> names = new List<string>();
        foreach (CustomProp prop in diagram.DocumentProps.CustomProps)
        {
            names.Add(prop.Name);
        }

        // Sort the names alphabetically (case-insensitive).
        names.Sort(StringComparer.OrdinalIgnoreCase);
        return names;
    }
}