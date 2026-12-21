using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;
        try
        {
            // Load the diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Define shape IDs to connect
        long shapeFromId = 7;
        long shapeToId = 494;

        // Get the first page (or a specific page by name)
        Page page = null;
        try
        {
            page = diagram.Pages[0];
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to retrieve page: {ex.Message}");
            return;
        }

        // Attempt to glue shapes; handle cases where gluing is disabled
        try
        {
            // Use the Center connection point for both shapes
            page.GlueShapes(shapeFromId, ConnectionPointPlace.Center, shapeToId);
            Console.WriteLine($"Successfully glued shape {shapeFromId} to shape {shapeToId}.");
        }
        catch (Exception ex)
        {
            // Error handling for gluing disabled or other issues
            Console.Error.WriteLine($"Error gluing shapes (IDs {shapeFromId} -> {shapeToId}): {ex.Message}");
        }

        // Save the modified diagram
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}