using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Log version and build number before saving
                Console.WriteLine($"Before Save - Version: {diagram.Version}, BuildCreated: {diagram.DocumentProps.BuildNumberCreated}");

                // Save the diagram to the output path
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                // Log version and build number after saving
                Console.WriteLine($"After Save - Version: {diagram.Version}, BuildEdited: {diagram.DocumentProps.BuildNumberEdited}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}