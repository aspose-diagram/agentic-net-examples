using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Output merged diagram
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the primary diagram (master)
            Diagram masterDiagram = new Diagram(inputPath);

            // Load the secondary diagram
            Diagram secondaryDiagram = new Diagram(secondPath);

            // Combine the secondary diagram into the master diagram.
            // This merges pages, masters, and all shapes (including OLE objects) while preserving their original positions.
            masterDiagram.Combine(secondaryDiagram);

            // Save the merged diagram
            masterDiagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}