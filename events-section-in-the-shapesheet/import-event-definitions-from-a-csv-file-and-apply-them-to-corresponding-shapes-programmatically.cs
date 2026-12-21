using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file
        string inputPath = "input.vsdx";
        // CSV file containing event definitions
        string csvPath = "events.csv";
        // Output diagram file
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"CSV file does not exist: {csvPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Read all lines from the CSV (skip empty lines)
            string[] lines = File.ReadAllLines(csvPath);
            foreach (string rawLine in lines)
            {
                if (string.IsNullOrWhiteSpace(rawLine))
                    continue;

                // Expected CSV format: ShapeId,EventName,Formula
                string[] parts = rawLine.Split(',');
                if (parts.Length < 3)
                {
                    Console.WriteLine($"Invalid CSV line (expected 3 columns): {rawLine}");
                    continue;
                }

                // Parse shape ID
                if (!long.TryParse(parts[0].Trim(), out long shapeId))
                {
                    Console.WriteLine($"Invalid ShapeId in line: {rawLine}");
                    continue;
                }

                string eventName = parts[1].Trim();
                string formula = parts[2].Trim();

                // Locate the shape across all pages
                Shape targetShape = null;
                foreach (Page page in diagram.Pages)
                {
                    try
                    {
                        targetShape = page.Shapes.GetShape(shapeId);
                        if (targetShape != null)
                            break;
                    }
                    catch
                    {
                        // GetShape throws if ID not found; ignore and continue
                    }
                }

                if (targetShape == null)
                {
                    Console.WriteLine($"Shape with ID {shapeId} not found.");
                    continue;
                }

                // Apply the formula to the appropriate event cell
                switch (eventName.ToLowerInvariant())
                {
                    case "eventdblclick":
                        targetShape.Event.EventDblClick.Ufe.F = formula;
                        break;
                    case "eventxfmod":
                        targetShape.Event.EventXFMod.Ufe.F = formula;
                        break;
                    case "eventdrop":
                        targetShape.Event.EventDrop.Ufe.F = formula;
                        break;
                    case "eventmultidrop":
                        targetShape.Event.EventMultiDrop.Ufe.F = formula;
                        break;
                    default:
                        Console.WriteLine($"Unsupported event name '{eventName}' for shape ID {shapeId}.");
                        break;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}