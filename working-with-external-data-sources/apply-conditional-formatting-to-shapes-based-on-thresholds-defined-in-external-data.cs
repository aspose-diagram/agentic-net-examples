using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // External CSV data path containing shape names and numeric values
        string csvPath = "data.csv";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {csvPath}");
            return;
        }

        // Load external data into a dictionary (shape name -> value)
        var shapeValues = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var line in File.ReadAllLines(csvPath))
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Expect format: ShapeName,Value
                var parts = line.Split(',');
                if (parts.Length < 2)
                    continue;

                string name = parts[0].Trim();
                if (double.TryParse(parts[1].Trim(), out double val))
                {
                    shapeValues[name] = val;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading CSV data: {ex.Message}");
            return;
        }

        // Define a threshold for conditional formatting
        double threshold = 50.0;

        // Load the diagram and apply conditional formatting
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape name exists in the external data
                        if (!string.IsNullOrEmpty(shape.NameU) && shapeValues.TryGetValue(shape.NameU, out double value))
                        {
                            // Apply fill color based on the threshold
                            if (value > threshold)
                            {
                                // Red fill for values above threshold
                                shape.Fill.FillForegnd.Value = "#FF0000";
                            }
                            else
                            {
                                // Green fill for values at or below threshold
                                shape.Fill.FillForegnd.Value = "#00FF00";
                            }

                            // Ensure solid fill pattern
                            shape.Fill.FillPattern.Value = 1; // Solid fill
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        Console.WriteLine("Conditional formatting applied successfully.");
    }
}