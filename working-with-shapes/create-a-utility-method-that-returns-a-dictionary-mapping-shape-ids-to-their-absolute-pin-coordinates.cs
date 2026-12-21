using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve absolute pin coordinates for all shapes
                Dictionary<long, (double PinX, double PinY)> shapePins = GetShapeAbsolutePins(diagram);

                // Output the results
                foreach (KeyValuePair<long, (double PinX, double PinY)> kvp in shapePins)
                {
                    Console.WriteLine($"Shape ID: {kvp.Key}, Absolute PinX: {kvp.Value.PinX}, Absolute PinY: {kvp.Value.PinY}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    /// <summary>
    /// Returns a dictionary mapping each shape's ID to its absolute PinX and PinY coordinates.
    /// For top‑level shapes the Pin values are already absolute. Grouped sub‑shapes are ignored
    /// because their absolute positions require additional matrix calculations not covered here.
    /// </summary>
    /// <param name="diagram">The loaded Aspose.Diagram Diagram object.</param>
    /// <returns>Dictionary where key is shape ID and value is a tuple of absolute PinX and PinY.</returns>
    static Dictionary<long, (double PinX, double PinY)> GetShapeAbsolutePins(Diagram diagram)
    {
        var result = new Dictionary<long, (double PinX, double PinY)>();

        // Iterate through all pages in the diagram
        foreach (Page page in diagram.Pages)
        {
            // Iterate through each shape on the current page
            foreach (Shape shape in page.Shapes)
            {
                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Retrieve the absolute PinX and PinY values
                double pinX = shape.XForm.PinX.Value;
                double pinY = shape.XForm.PinY.Value;

                // Store the coordinates using the shape's unique ID
                result[shape.ID] = (pinX, pinY);
            }
        }

        return result;
    }
}