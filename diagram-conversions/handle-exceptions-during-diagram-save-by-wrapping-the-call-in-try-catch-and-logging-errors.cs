using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block to ensure proper disposal.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Attempt to save the diagram and handle any errors that occur during saving.
                try
                {
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            // Handle errors that may occur while loading the diagram.
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}