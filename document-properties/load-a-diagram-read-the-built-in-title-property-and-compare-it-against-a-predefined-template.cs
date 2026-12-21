using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define input diagram path and template title.
        string inputPath = "input.vsdx";
        string templateTitle = "My Template Title";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the built‑in Title property from document properties.
                string diagramTitle = diagram.DocumentProps.Title ?? string.Empty;

                // Compare the diagram title with the predefined template title.
                if (string.Equals(diagramTitle, templateTitle, StringComparison.Ordinal))
                {
                    Console.WriteLine("Title matches the template.");
                }
                else
                {
                    Console.WriteLine($"Title does not match the template. Diagram title: \"{diagramTitle}\"");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}