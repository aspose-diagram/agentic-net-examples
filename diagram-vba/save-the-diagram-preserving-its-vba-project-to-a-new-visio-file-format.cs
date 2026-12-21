using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdm";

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
                // Output basic VBA project information if present.
                if (diagram.VbaProject != null)
                {
                    Console.WriteLine($"VBA Project Name: {diagram.VbaProject.Name}");
                    Console.WriteLine($"Is Signed: {diagram.VbaProject.IsSigned}");
                    Console.WriteLine($"Is Protected: {diagram.VbaProject.IsProtected}");

                    // List all VBA modules.
                    foreach (VbaModule module in diagram.VbaProject.Modules)
                    {
                        Console.WriteLine($"Module Name: {module.Name}");
                    }
                }
                else
                {
                    Console.WriteLine("No VBA project found in the diagram.");
                }

                // Save the diagram to a macro‑enabled format to preserve VBA.
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}