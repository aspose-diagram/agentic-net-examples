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
        // Temporary SVG file path used by Shape.ToSvg
        string tempSvgPath = "temp.svg";
        // Final output SVG file path
        string outputPath = "output.svg";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page (index 0)
                Page page = diagram.Pages[0];

                // Define the ID of the shape to export (example uses shape ID 1)
                long shapeId = 1;

                // Retrieve the shape by its ID
                Shape shape = page.Shapes.GetShape(shapeId);
                if (shape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {shapeId} not found on page 0.");
                    return;
                }

                // Configure SVG export options
                SVGSaveOptions svgOptions = new SVGSaveOptions();

                // Export the shape to a temporary SVG file
                shape.ToSvg(tempSvgPath, svgOptions);
            }

            // Read the SVG content from the temporary file
            string svgContent = File.ReadAllText(tempSvgPath);

            // Write the SVG string to the final output file
            File.WriteAllText(outputPath, svgContent);

            // Clean up the temporary file
            if (File.Exists(tempSvgPath))
            {
                File.Delete(tempSvgPath);
            }

            Console.WriteLine($"Shape exported to SVG successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}