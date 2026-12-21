using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Check if the diagram contains a VBA project
                if (diagram.VbaProject != null)
                {
                    // Enumerate all VBA modules and output their names
                    foreach (VbaModule module in diagram.VbaProject.Modules)
                    {
                        Console.WriteLine(module.Name);
                    }
                }
                else
                {
                    // Inform the user that no VBA project was found
                    Console.WriteLine("No VBA project found in the diagram.");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}