using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output image path
        string outputPath = "output.png";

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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape has any hyperlinks
                        if (shape.Hyperlinks != null && shape.Hyperlinks.Count > 0)
                        {
                            // Determine a position for the hyperlink indicator (offset from the shape)
                            double indicatorOffset = 0.2; // offset in drawing units
                            double pinX = shape.XForm.PinX.Value + indicatorOffset;
                            double pinY = shape.XForm.PinY.Value + indicatorOffset;

                            // Add a small ellipse shape as an indicator
                            long indicatorId = page.AddShape(pinX, pinY, "Ellipse");
                            Shape indicator = page.Shapes.GetShape(indicatorId);

                            // Set a small size for the indicator
                            indicator.SetWidth(0.2);
                            indicator.SetHeight(0.2);

                            // Set the fill color to red using the FillForegnd cell (hex string)
                            indicator.Fill.FillForegnd.Value = "#FF0000";

                            // Set the line color to white (invisible on white background)
                            indicator.Line.LineColor.Value = "#FFFFFF";
                        }
                    }
                }

                // Prepare image save options for PNG export
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                // Export the modified diagram as an image
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Hyperlink map image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}