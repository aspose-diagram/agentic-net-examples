using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Save diagram to CSV format
            diagram.Save(outputPath, SaveFileFormat.Csv);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        try
        {
            // Count total shapes across all pages
            int shapeCount = 0;
            Diagram diagramForCount = new Diagram(inputPath);
            foreach (Page page in diagramForCount.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;
                    shapeCount++;
                }
            }

            // Read all lines from the generated CSV
            string[] csvLines = File.ReadAllLines(outputPath);

            // CSV is expected to have a header row plus one row per shape
            int expectedLineCount = shapeCount + 1;

            // Verify line count matches expectation
            if (csvLines.Length != expectedLineCount)
            {
                throw new Exception($"CSV row count mismatch. Expected {expectedLineCount} lines (header + {shapeCount} shapes) but found {csvLines.Length} lines.");
            }
            else
            {
                Console.WriteLine($"CSV validation succeeded. Found {shapeCount} shape rows as expected.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Validation error: {ex.Message}");
        }
    }
}