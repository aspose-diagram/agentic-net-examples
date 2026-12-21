using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (original diagram)
        string inputPath = "input.vsdx";
        // Output Visio file (updated diagram)
        string outputPath = "output.vsdx";

        // Ensure the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // TODO: Apply any required updates to the diagram here.
                // Example (optional): diagram.DocumentProperties.Title = "Updated Diagram";

                // Save the diagram preserving the original Visio format (VSDX)
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during loading or saving
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}