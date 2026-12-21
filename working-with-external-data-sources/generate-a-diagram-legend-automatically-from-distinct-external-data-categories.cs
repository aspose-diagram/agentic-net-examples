using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect distinct categories from shape comments
                HashSet<string> categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True) continue;

                        string comment = shape.Misc?.Comment?.Value;
                        if (!string.IsNullOrWhiteSpace(comment))
                        {
                            categories.Add(comment.Trim());
                        }
                    }
                }

                // If no categories found, nothing to do
                if (categories.Count == 0)
                {
                    Console.WriteLine("No categories found in shape comments.");
                }
                else
                {
                    // Use the first page to place the legend
                    Page legendPage = diagram.Pages[0];

                    // Add a rectangle as the legend container
                    double containerX = 0.5;
                    double containerY = 0.5;
                    double containerWidth = 3.0;
                    double containerHeight = 0.5 + categories.Count * 0.4;
                    long containerId = legendPage.AddShape(containerX, containerY, containerWidth, containerHeight, "Rectangle");
                    Shape containerShape = legendPage.Shapes.GetShape(containerId);

                    // Set container title text
                    containerShape.Text.Value.Clear();
                    containerShape.Text.Value.Add(new Txt("Legend"));

                    // Position for the first entry inside the container
                    double startX = containerX + 0.1;
                    double startY = containerY + 0.3;
                    double entryHeight = 0.35;
                    double entryWidth = containerWidth - 0.2;

                    int index = 0;
                    foreach (string cat in categories)
                    {
                        double yPos = startY + index * entryHeight;
                        // Add a text shape for each category
                        Shape textShape = legendPage.AddText(startX, yPos, entryWidth, entryHeight, cat);
                        // Ensure the text shape has only the desired text
                        textShape.Text.Value.Clear();
                        textShape.Text.Value.Add(new Txt(cat));
                        index++;
                    }
                }

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}