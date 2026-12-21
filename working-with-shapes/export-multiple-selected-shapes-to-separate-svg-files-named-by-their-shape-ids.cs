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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (mandatory pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // NOTE: The API does not expose a 'Select' property for Shape.
                        // As a fallback, export all non-deleted shapes.
                        // If a selection mechanism becomes available, replace this condition accordingly.

                        // Build the output SVG file name using the shape ID
                        string outputFile = $"shape_{shape.ID}.svg";

                        // Create default SVG save options
                        SVGSaveOptions svgOptions = new SVGSaveOptions();

                        // Export the shape to an SVG file
                        shape.ToSvg(outputFile, svgOptions);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}