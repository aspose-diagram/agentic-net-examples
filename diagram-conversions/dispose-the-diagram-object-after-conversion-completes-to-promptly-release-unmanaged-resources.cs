using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure it is disposed after conversion
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Convert and save the diagram to PDF format
                diagram.Save(outputPath, SaveFileFormat.Pdf);
            } // Diagram is disposed here
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading or saving
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}