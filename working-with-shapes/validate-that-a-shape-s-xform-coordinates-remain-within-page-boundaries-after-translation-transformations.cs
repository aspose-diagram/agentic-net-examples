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

        // Translation offsets (in inches)
        double offsetX = 1.0;
        double offsetY = 1.0;

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Retrieve page dimensions
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Apply translation to the shape's position
                    shape.XForm.PinX.Value += offsetX;
                    shape.XForm.PinY.Value += offsetY;

                    // Calculate shape bounds based on its center (PinX/PinY) and size
                    double halfWidth = shape.XForm.Width.Value / 2.0;
                    double halfHeight = shape.XForm.Height.Value / 2.0;

                    double left = shape.XForm.PinX.Value - halfWidth;
                    double right = shape.XForm.PinX.Value + halfWidth;
                    double bottom = shape.XForm.PinY.Value - halfHeight;
                    double top = shape.XForm.PinY.Value + halfHeight;

                    // Validate that the shape remains within page boundaries
                    bool outOfBounds = left < 0 || bottom < 0 || right > pageWidth || top > pageHeight;

                    if (outOfBounds)
                    {
                        Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} is out of bounds after translation.");
                        Console.Error.WriteLine($"  Bounds: Left={left}, Right={right}, Bottom={bottom}, Top={top}");
                        Console.Error.WriteLine($"  Page size: Width={pageWidth}, Height={pageHeight}");
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}