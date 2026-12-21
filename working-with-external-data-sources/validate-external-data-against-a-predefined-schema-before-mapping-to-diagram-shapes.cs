using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // External CSV data file
        string csvPath = "data.csv";
        // Output Visio diagram file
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

        // Read CSV lines
        string[] csvLines;
        try
        {
            csvLines = File.ReadAllLines(csvPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to read CSV file: {ex.Message}");
            return;
        }

        // Ensure there is at least a header and one data row
        if (csvLines.Length < 2)
        {
            Console.Error.WriteLine("CSV file does not contain data rows.");
            return;
        }

        // Validate header matches expected schema: ShapeId,Text,FillColor
        string[] headerColumns = csvLines[0].Split(',');
        if (headerColumns.Length != 3 ||
            !headerColumns[0].Trim().Equals("ShapeId", StringComparison.OrdinalIgnoreCase) ||
            !headerColumns[1].Trim().Equals("Text", StringComparison.OrdinalIgnoreCase) ||
            !headerColumns[2].Trim().Equals("FillColor", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("CSV header does not match required schema: ShapeId, Text, FillColor");
            return;
        }

        // Parse and validate each data row
        var dataRows = new System.Collections.Generic.List<(long ShapeId, string Text, string FillColor)>();
        for (int i = 1; i < csvLines.Length; i++)
        {
            string line = csvLines[i];
            if (string.IsNullOrWhiteSpace(line))
                continue; // skip empty lines

            string[] fields = line.Split(',');
            if (fields.Length != 3)
            {
                Console.Error.WriteLine($"CSV line {i + 1} does not have exactly 3 fields.");
                return;
            }

            // Validate ShapeId as long
            if (!long.TryParse(fields[0].Trim(), out long shapeId))
            {
                Console.Error.WriteLine($"CSV line {i + 1}: ShapeId is not a valid integer.");
                return;
            }

            string text = fields[1].Trim();
            string fillColor = fields[2].Trim();

            if (string.IsNullOrEmpty(fillColor))
            {
                Console.Error.WriteLine($"CSV line {i + 1}: FillColor is empty.");
                return;
            }

            dataRows.Add((shapeId, text, fillColor));
        }

        // Load diagram and apply data to shapes
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Process each validated row
                foreach (var row in dataRows)
                {
                    // Locate shape on the first page (adjust if needed)
                    Page page = diagram.Pages[0];
                    Shape shape = page.Shapes.GetShape(row.ShapeId);
                    if (shape == null)
                    {
                        Console.Error.WriteLine($"Shape with ID {row.ShapeId} not found on page 0.");
                        continue;
                    }

                    // Update shape text
                    shape.Text.Value.Clear();
                    shape.Text.Value.Add(new Txt(row.Text));

                    // Update shape fill foreground color
                    shape.Fill.FillForegnd.Value = row.FillColor;

                    // Refresh shape to apply changes
                    shape.RefreshData();
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Aspose.Diagram operation failed: {ex.Message}");
        }
    }
}