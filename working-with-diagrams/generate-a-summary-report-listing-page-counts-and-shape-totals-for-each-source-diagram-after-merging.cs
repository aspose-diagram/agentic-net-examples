using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Output merged diagram and summary report
        string outputPath = "merged.vsdx";
        string outputReportPath = "summary.txt";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the first diagram (target) and compute its statistics
            using (Diagram targetDiagram = new Diagram(inputPath))
            {
                int targetPageCount = targetDiagram.Pages.Count;
                int targetShapeCount = 0;
                foreach (Page page in targetDiagram.Pages)
                {
                    targetShapeCount += page.Shapes.Count;
                }

                // Load the second diagram (source) and compute its statistics
                using (Diagram sourceDiagram = new Diagram(secondPath))
                {
                    int sourcePageCount = sourceDiagram.Pages.Count;
                    int sourceShapeCount = 0;
                    foreach (Page page in sourceDiagram.Pages)
                    {
                        sourceShapeCount += page.Shapes.Count;
                    }

                    // Merge the source diagram into the target diagram
                    targetDiagram.Combine(sourceDiagram);

                    // Save the merged diagram
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);

                    // Build the summary report
                    string report = $"Diagram: {inputPath}{Environment.NewLine}" +
                                    $"Pages: {targetPageCount}{Environment.NewLine}" +
                                    $"Shapes: {targetShapeCount}{Environment.NewLine}{Environment.NewLine}" +
                                    $"Diagram: {secondPath}{Environment.NewLine}" +
                                    $"Pages: {sourcePageCount}{Environment.NewLine}" +
                                    $"Shapes: {sourceShapeCount}{Environment.NewLine}";

                    // Write the report to a text file
                    File.WriteAllText(outputReportPath, report);

                    Console.WriteLine("Merging completed and summary report generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}