using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each Window in the diagram.
            foreach (Window window in diagram.Windows)
            {
                // Log window identifier and visibility settings.
                Console.WriteLine($"Window ID: {window.ID}");
                Console.WriteLine($"  ShowGrid: {window.ShowGrid}");
                Console.WriteLine($"  ShowGuides: {window.ShowGuides}");
                Console.WriteLine($"  ShowRulers: {window.ShowRulers}");
                Console.WriteLine($"  ShowPageBreaks: {window.ShowPageBreaks}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}