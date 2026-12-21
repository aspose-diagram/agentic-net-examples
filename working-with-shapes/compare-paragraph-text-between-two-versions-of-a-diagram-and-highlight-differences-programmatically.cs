using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        // Output diagram path
        string outputPath = "output.vsdx";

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
            // Load the first diagram
            using (Diagram diagram1 = new Diagram(inputPath))
            {
                // Load the second diagram
                using (Diagram diagram2 = new Diagram(secondPath))
                {
                    // Determine the number of pages to compare
                    int pageCount = Math.Min(diagram1.Pages.Count, diagram2.Pages.Count);

                    // Iterate through each page
                    for (int p = 0; p < pageCount; p++)
                    {
                        // Retrieve corresponding pages
                        Page page1 = diagram1.Pages[p];
                        Page page2 = diagram2.Pages[p];

                        // Iterate through each shape on the first page
                        foreach (Shape shape1 in page1.Shapes)
                        {
                            // Attempt to locate the shape with the same ID on the second page
                            Shape shape2 = null;
                            try
                            {
                                shape2 = page2.Shapes.GetShape(shape1.ID);
                            }
                            catch
                            {
                                // Shape not found; skip to next shape
                                continue;
                            }

                            if (shape2 == null)
                                continue;

                            // Extract plain text from both shapes
                            string text1 = shape1.Text?.Value?.Text ?? string.Empty;
                            string text2 = shape2.Text?.Value?.Text ?? string.Empty;

                            // Compare texts; if they differ, highlight the shape in the first diagram
                            if (!string.Equals(text1, text2, StringComparison.Ordinal))
                            {
                                try
                                {
                                    // Apply a light red fill to indicate a difference
                                    shape1.Fill.FillForegnd.Value = "#FFCCCC";
                                    // Apply a red border color
                                    shape1.Line.LineColor.Value = "#FF0000";
                                }
                                catch (Exception ex)
                                {
                                    Console.Error.WriteLine($"Failed to highlight shape ID {shape1.ID}: {ex.Message}");
                                }
                            }
                        }
                    }

                    // Save the modified first diagram with highlights
                    diagram1.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}