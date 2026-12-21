using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve original page dimensions
                    double pageWidth = page.PageSheet.PageProps.PageWidth?.Value ?? 0.0;
                    double pageHeight = page.PageSheet.PageProps.PageHeight?.Value ?? 0.0;

                    // Retrieve scaling factors (default to 1 if not set)
                    double scaleX = page.PageSheet.PrintProps.ScaleX?.Value ?? 1.0;
                    double scaleY = page.PageSheet.PrintProps.ScaleY?.Value ?? 1.0;

                    // Calculate scaled page boundaries
                    double scaledWidth = pageWidth * scaleX;
                    double scaledHeight = pageHeight * scaleY;

                    // Iterate through all annotations (comments) on the page
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // Get comment position
                        double x = annotation.X?.Value ?? 0.0;
                        double y = annotation.Y?.Value ?? 0.0;
                        string commentText = annotation.Comment?.Value ?? string.Empty;

                        // Validate X coordinate
                        bool xValid = x >= 0 && x <= scaledWidth;
                        // Validate Y coordinate
                        bool yValid = y >= 0 && y <= scaledHeight;

                        if (xValid && yValid)
                        {
                            Console.WriteLine($"Page '{page.Name ?? "Unnamed"}' - Comment '{commentText}' is within bounds at ({x}, {y}).");
                        }
                        else
                        {
                            Console.Error.WriteLine($"Page '{page.Name ?? "Unnamed"}' - Comment '{commentText}' is OUT OF BOUNDS at ({x}, {y}). Scaled page size: {scaledWidth} x {scaledHeight}.");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}