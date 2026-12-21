using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Input CSV file path (expects: ShapeId,Data1,Data2,Data3)
        string csvPath = "input.csv";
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
            // Load the source diagram
            Diagram diagram = new Diagram(inputPath);

            // Read CSV lines
            using (StreamReader reader = new StreamReader(csvPath))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    // Skip empty lines
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Split CSV fields (simple split, assumes no commas inside values)
                    string[] fields = line.Split(',');

                    // Need at least the ShapeId column
                    if (fields.Length < 1)
                        continue;

                    // Parse shape ID
                    if (!long.TryParse(fields[0].Trim(), out long shapeId))
                        continue;

                    // Locate the shape across all pages
                    Shape? targetShape = null;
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
                            // Shape not on this page, continue searching
                        }
                    }

                    // If shape not found, skip this row
                    if (targetShape == null)
                        continue;

                    // Bind CSV data to shape's Data fields (if present)
                    if (fields.Length > 1)
                        targetShape.Data1 = fields[1].Trim();
                    if (fields.Length > 2)
                        targetShape.Data2 = fields[2].Trim();
                    if (fields.Length > 3)
                        targetShape.Data3 = fields[3].Trim();
                }
            }

            // Refresh diagram to apply changes
            diagram.Refresh();

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}