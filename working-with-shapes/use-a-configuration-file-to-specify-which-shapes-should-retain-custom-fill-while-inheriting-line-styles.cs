using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Configuration file that lists shape IDs (one per line) to retain custom fill
        string configPath = "config.txt";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {configPath}");
            return;
        }

        // Load the diagram inside a try/catch block
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Read shape IDs from the configuration file
        HashSet<long> retainFillShapeIds = new HashSet<long>();
        try
        {
            foreach (string line in File.ReadAllLines(configPath))
            {
                if (long.TryParse(line.Trim(), out long id))
                {
                    retainFillShapeIds.Add(id);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to read configuration file: {ex.Message}");
            return;
        }

        // Iterate through all pages and shapes
        try
        {
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // If the shape ID is listed in the config, keep its custom fill
                    // and force line style inheritance.
                    if (retainFillShapeIds.Contains(shape.ID))
                    {
                        // Retain custom fill – no action needed.

                        // Enable line inheritance by setting the line color cell to INHERITED().
                        // This makes the shape adopt line styling from its parent/master.
                        shape.Line.LineColor.Ufe.F = "INHERITED()";

                        // Optionally, inherit other line attributes (weight, pattern) if needed:
                        // shape.Line.LineWeight.Ufe.F = "INHERITED()";
                        // shape.Line.LinePattern.Ufe.F = "INHERITED()";
                    }
                    else
                    {
                        // For shapes not in the list, ensure they inherit fill from parent.
                        // Set fill foreground to INHERITED().
                        shape.Fill.FillForegnd.Ufe.F = "INHERITED()";

                        // Optionally, inherit fill background as well:
                        // shape.Fill.FillBkgnd.Ufe.F = "INHERITED()";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error while processing shapes: {ex.Message}");
            return;
        }

        // Save the modified diagram
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
            return;
        }

        Console.WriteLine("Diagram processing completed successfully.");
    }
}