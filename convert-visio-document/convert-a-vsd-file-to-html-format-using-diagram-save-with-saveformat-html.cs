using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (VSD) and output HTML file paths
        string inputPath = "input.vsd";
        string outputPath = "output.html";

        // Ensure the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram using a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Export the diagram to HTML format
                diagram.Save(outputPath, SaveFileFormat.Html);
                Console.WriteLine($"Diagram successfully saved to HTML: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading or saving
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}