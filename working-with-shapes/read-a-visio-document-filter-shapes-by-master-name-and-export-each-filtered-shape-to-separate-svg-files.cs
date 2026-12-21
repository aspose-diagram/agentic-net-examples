using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (change as needed)
        string inputPath = "input.vsdx";
        // Output folder for SVG files
        string outputFolder = "output";
        // Master name to filter shapes by (change as needed)
        string masterName = "TargetMaster";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has a master and matches the requested master name
                    if (shape.Master != null && shape.Master.Name == masterName)
                    {
                        // Prepare SVG export options (default settings)
                        SVGSaveOptions svgOptions = new SVGSaveOptions();

                        // Build a unique file name for the shape
                        string fileName = $"shape_{shape.ID}_{masterName}.svg";
                        string outputPath = Path.Combine(outputFolder, fileName);

                        // Export the shape to SVG
                        shape.ToSvg(outputPath, svgOptions);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}