using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output DXF file path
        string outputPath = "output.dxf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes to access geometry data
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Access the geometry collection of the shape
                    // (Each shape may contain one or more geometry sections)
                    var geoms = shape.Geoms;
                    // Example: output geometry count for debugging purposes
                    Console.WriteLine($"Shape ID {shape.ID} has {geoms.Count} geometry sections.");
                    
                    // NOTE: Aspose.Diagram does not provide a direct API to simplify curves with a tolerance.
                    // The current implementation exports the original geometry without simplification.
                }
            }

            // Export the diagram (including all shapes) to DXF format
            diagram.Save(outputPath, SaveFileFormat.Dxf);
            Console.WriteLine($"Diagram exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}