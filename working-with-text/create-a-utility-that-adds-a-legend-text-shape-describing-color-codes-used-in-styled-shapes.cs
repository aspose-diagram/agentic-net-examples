using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Collect distinct fill background color codes from non‑deleted shapes
                HashSet<string> colorCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (Shape shape in page.Shapes)
                {
                    // Skip shapes that are marked as deleted
                    if (shape.Del == BOOL.True)
                        continue;

                    // Retrieve the fill background color if it is set
                    string color = shape.Fill?.FillBkgnd?.Value;
                    if (!string.IsNullOrEmpty(color))
                    {
                        colorCodes.Add(color);
                    }
                }

                // Build the legend text
                string legendText = "Legend of Fill Colors:\n";
                foreach (string color in colorCodes)
                {
                    legendText += $"{color}\n";
                }

                // Determine position and size for the legend shape
                // Use page dimensions from PageProps
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;
                double pinX = 1.0; // left margin
                double pinY = pageHeight - 1.0; // near top of the page
                double width = 5.0;
                double height = 5.0;

                // Add the legend as a text shape
                Shape legendShape = page.AddText(pinX, pinY, width, height, legendText);

                // Make the legend shape transparent (no fill)
                legendShape.Fill.FillPattern.Value = 0; // No fill pattern

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}