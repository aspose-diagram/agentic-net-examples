using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files and output report path
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        string outputReportPath = "diff_report.txt";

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
            // Load both diagrams inside using blocks
            using (Diagram diagram1 = new Diagram(inputPath))
            using (Diagram diagram2 = new Diagram(secondPath))
            {
                // Ensure both diagrams contain at least one page
                if (diagram1.Pages.Count == 0 || diagram2.Pages.Count == 0)
                {
                    Console.Error.WriteLine("One of the diagrams does not contain any pages.");
                    return;
                }

                // Compare the first page of each diagram
                Page page1 = diagram1.Pages[0];
                Page page2 = diagram2.Pages[0];

                // Prepare the diff report writer
                using (StreamWriter writer = new StreamWriter(outputReportPath, false))
                {
                    writer.WriteLine("=== Diagram Pages Visual Diff Report ===");
                    writer.WriteLine($"Page 1: {page1.Name ?? "Unnamed"}");
                    writer.WriteLine($"Page 2: {page2.Name ?? "Unnamed"}");
                    writer.WriteLine();

                    // Compare shape counts
                    int shapeCount1 = page1.Shapes.Count;
                    int shapeCount2 = page2.Shapes.Count;
                    if (shapeCount1 != shapeCount2)
                    {
                        writer.WriteLine($"Shape count differs: Page1 has {shapeCount1}, Page2 has {shapeCount2}");
                    }

                    // Compare shapes up to the smaller count
                    int minCount = Math.Min(shapeCount1, shapeCount2);
                    for (int i = 0; i < minCount; i++)
                    {
                        // Retrieve shapes by index (indexer works for sequential access)
                        Shape shape1 = page1.Shapes[i];
                        Shape shape2 = page2.Shapes[i];

                        // Skip shapes that are marked as deleted in both diagrams
                        if (shape1.Del == BOOL.True && shape2.Del == BOOL.True)
                            continue;

                        // Compare master (shape type) names
                        string master1 = shape1.Master?.Name ?? "None";
                        string master2 = shape2.Master?.Name ?? "None";
                        if (!master1.Equals(master2, StringComparison.Ordinal))
                        {
                            writer.WriteLine($"Shape {i + 1} master changed: '{master1}' -> '{master2}'");
                        }

                        // Compare plain text content
                        string text1 = shape1.Text?.Value?.Text ?? string.Empty;
                        string text2 = shape2.Text?.Value?.Text ?? string.Empty;
                        if (!text1.Equals(text2, StringComparison.Ordinal))
                        {
                            writer.WriteLine($"Shape {i + 1} text changed: \"{text1}\" -> \"{text2}\"");
                        }

                        // Compare position (PinX, PinY)
                        double pinX1 = shape1.XForm?.PinX?.Value ?? 0.0;
                        double pinY1 = shape1.XForm?.PinY?.Value ?? 0.0;
                        double pinX2 = shape2.XForm?.PinX?.Value ?? 0.0;
                        double pinY2 = shape2.XForm?.PinY?.Value ?? 0.0;
                        if (Math.Abs(pinX1 - pinX2) > 0.001 || Math.Abs(pinY1 - pinY2) > 0.001)
                        {
                            writer.WriteLine($"Shape {i + 1} position changed: ({pinX1}, {pinY1}) -> ({pinX2}, {pinY2})");
                        }

                        // Compare size (Width, Height)
                        double width1 = shape1.XForm?.Width?.Value ?? 0.0;
                        double height1 = shape1.XForm?.Height?.Value ?? 0.0;
                        double width2 = shape2.XForm?.Width?.Value ?? 0.0;
                        double height2 = shape2.XForm?.Height?.Value ?? 0.0;
                        if (Math.Abs(width1 - width2) > 0.001 || Math.Abs(height1 - height2) > 0.001)
                        {
                            writer.WriteLine($"Shape {i + 1} size changed: ({width1} x {height1}) -> ({width2} x {height2})");
                        }

                        // Compare connector flag (OneD) – this is a native bool
                        if (shape1.OneD != shape2.OneD)
                        {
                            writer.WriteLine($"Shape {i + 1} connector flag changed: {shape1.OneD} -> {shape2.OneD}");
                        }
                    }

                    writer.WriteLine();
                    writer.WriteLine("=== End of Report ===");
                }

                Console.WriteLine($"Diff report generated at: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}