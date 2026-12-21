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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page (adjust as needed)
            Page page = diagram.Pages[0];

            // Locate the template shape by its NameU (change "TemplateShape" as required)
            Shape? templateShape = null;
            foreach (Shape shape in page.Shapes)
            {
                if (shape.NameU == "TemplateShape")
                {
                    templateShape = shape;
                    break;
                }
            }

            // Fallback: use the first shape if a named template is not found
            if (templateShape == null && page.Shapes.Count > 0)
            {
                templateShape = page.Shapes[0];
            }

            // If still not found, abort
            if (templateShape == null)
            {
                Console.Error.WriteLine("No template shape found in the diagram.");
                return;
            }

            // Store geometry values from the template shape
            double templatePinX = templateShape.XForm.PinX.Value;
            double templatePinY = templateShape.XForm.PinY.Value;
            double templateWidth = templateShape.XForm.Width.Value;
            double templateHeight = templateShape.XForm.Height.Value;
            double templateAngle = templateShape.XForm.Angle.Value;

            // Copy geometry to all other shapes on the page
            foreach (Shape shape in page.Shapes)
            {
                // Skip the template shape itself
                if (shape.ID == templateShape.ID)
                    continue;

                // Apply geometry from the template
                shape.XForm.PinX.Value = templatePinX;
                shape.XForm.PinY.Value = templatePinY;
                shape.XForm.Width.Value = templateWidth;
                shape.XForm.Height.Value = templateHeight;
                shape.XForm.Angle.Value = templateAngle;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine("Geometry copied and diagram saved successfully.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}