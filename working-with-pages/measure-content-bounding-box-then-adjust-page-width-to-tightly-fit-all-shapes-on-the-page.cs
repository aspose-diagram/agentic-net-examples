using System;
using System.IO;
using Aspose.Diagram;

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
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Initialize bounding box extremes
                    double minLeft = double.MaxValue;
                    double maxRight = double.MinValue;

                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve shape geometry
                        double pinX = shape.XForm.PinX.Value;
                        double width = shape.XForm.Width.Value;

                        // Calculate left and right extents of the shape
                        double left = pinX - (width / 2.0);
                        double right = pinX + (width / 2.0);

                        // Update bounding box extremes
                        if (left < minLeft) minLeft = left;
                        if (right > maxRight) maxRight = right;
                    }

                    // If no shapes were found, skip width adjustment
                    if (minLeft == double.MaxValue || maxRight == double.MinValue)
                        continue;

                    // Compute the new page width to tightly fit the content
                    double newPageWidth = maxRight - minLeft;

                    // Apply the new width to the page
                    page.PageSheet.PageProps.PageWidth.Value = newPageWidth;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}