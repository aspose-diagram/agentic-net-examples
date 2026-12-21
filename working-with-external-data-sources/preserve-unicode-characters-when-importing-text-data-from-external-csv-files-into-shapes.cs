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
        // CSV file containing shape IDs and Unicode text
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

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Assume we work with the first page
            Page page = diagram.Pages[0];

            // Read all lines from the CSV (UTF-8 by default preserves Unicode)
            string[] lines = File.ReadAllLines(csvPath);
            foreach (string line in lines)
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Simple CSV split: first comma separates ShapeId and Text
                int firstComma = line.IndexOf(',');
                if (firstComma < 0)
                    continue; // Invalid line format

                string idPart = line.Substring(0, firstComma).Trim();
                string textPart = line.Substring(firstComma + 1).Trim();

                // Parse shape ID
                if (!long.TryParse(idPart, out long shapeId))
                    continue; // Invalid ID

                // Retrieve the shape by ID
                Shape shape = page.Shapes.GetShape(shapeId);
                if (shape == null)
                    continue; // Shape not found

                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Replace the shape's text with Unicode content
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt(textPart));
            }

            // Save the modified diagram preserving Unicode characters
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}