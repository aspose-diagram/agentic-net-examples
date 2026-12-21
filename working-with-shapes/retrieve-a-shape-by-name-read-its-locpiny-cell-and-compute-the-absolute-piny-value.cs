using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Name of the shape to locate
        string targetShapeName = "MyShape";

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            Shape? foundShape = null;

            // Iterate through all pages and shapes to find the shape by its universal name
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Compare the shape's NameU (universal name) with the target name
                    if (shape.NameU == targetShapeName)
                    {
                        foundShape = shape;
                        break;
                    }
                }
                if (foundShape != null)
                    break;
            }

            if (foundShape == null)
            {
                Console.Error.WriteLine($"Shape with name \"{targetShapeName}\" not found.");
                return;
            }

            // Read the LocPinY cell (local pin Y offset)
            double locPinY = foundShape.XForm.LocPinY.Value;

            // Read the PinY cell (shape's Y position on the page)
            double pinY = foundShape.XForm.PinY.Value;

            // Compute the absolute PinY value (page coordinate of the shape's pin)
            double absolutePinY = pinY + locPinY;

            // Output the result
            Console.WriteLine($"Shape \"{targetShapeName}\" LocPinY: {locPinY}");
            Console.WriteLine($"Shape \"{targetShapeName}\" PinY: {pinY}");
            Console.WriteLine($"Absolute PinY value: {absolutePinY}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}