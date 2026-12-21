using System;
using System.IO;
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
                // Work with the first page
                Page page = diagram.Pages[0];

                // Retrieve page dimensions (in inches)
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Define a 10‑pixel margin (convert to inches assuming 96 DPI)
                double dpi = 96.0;
                double marginInches = 10.0 / dpi;

                // Find the first rectangle shape on the page
                Shape? rectangleShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape is not deleted and has a master
                    if (shape.Del == BOOL.False && shape.Master != null &&
                        shape.Master.Name.Equals("Rectangle", StringComparison.OrdinalIgnoreCase))
                    {
                        rectangleShape = shape;
                        break;
                    }
                }

                if (rectangleShape == null)
                {
                    Console.Error.WriteLine("No rectangle shape found on the first page.");
                    return;
                }

                // Get shape dimensions (in inches)
                double shapeWidth = rectangleShape.XForm.Width.Value;
                double shapeHeight = rectangleShape.XForm.Height.Value;

                // Calculate new center position for the rectangle
                double newPinX = marginInches + shapeWidth / 2.0;
                double newPinY = pageHeight - marginInches - shapeHeight / 2.0;

                // Align the rectangle to the top‑left corner with the margin
                rectangleShape.XForm.PinX.Value = newPinX;
                rectangleShape.XForm.PinY.Value = newPinY;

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