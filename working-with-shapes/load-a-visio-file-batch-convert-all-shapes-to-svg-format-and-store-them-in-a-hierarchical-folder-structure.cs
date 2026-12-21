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

        // Output folder for SVG files
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                int pageIndex = 0;
                foreach (Page page in diagram.Pages)
                {
                    pageIndex++;

                    // Create a subfolder for the current page
                    string pageFolder = Path.Combine(outputFolder, $"Page_{pageIndex}");
                    Directory.CreateDirectory(pageFolder);

                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        try
                        {
                            // Prepare SVG save options (default settings)
                            SVGSaveOptions svgOptions = new SVGSaveOptions();

                            // Build the output file name using the shape ID
                            string shapeFileName = $"Shape_{shape.ID}.svg";
                            string shapeFilePath = Path.Combine(pageFolder, shapeFileName);

                            // Export the shape to SVG
                            shape.ToSvg(shapeFilePath, svgOptions);
                        }
                        catch (Exception exShape)
                        {
                            Console.Error.WriteLine($"Error exporting shape ID {shape.ID} on page {pageIndex}: {exShape.Message}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}