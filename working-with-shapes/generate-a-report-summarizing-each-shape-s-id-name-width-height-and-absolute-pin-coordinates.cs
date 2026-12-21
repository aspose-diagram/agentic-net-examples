using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output report file
        string outputReportPath = "outputReport.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Open a writer for the report
            using (StreamWriter writer = new StreamWriter(outputReportPath))
            {
                // Write header
                writer.WriteLine("ShapeID,Name,Width,Height,AbsPinX,AbsPinY");

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve basic shape information
                        long shapeId = shape.ID;
                        string shapeName = shape.NameU ?? string.Empty;
                        double width = shape.XForm.Width.Value;
                        double height = shape.XForm.Height.Value;

                        // Compute absolute pin coordinates
                        GetAbsolutePin(shape, out double absPinX, out double absPinY);

                        // Write CSV line
                        writer.WriteLine($"{shapeId},{shapeName},{width},{height},{absPinX},{absPinY}");
                    }
                }
            }

            Console.WriteLine($"Report generated successfully at: {outputReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Recursively calculates absolute PinX and PinY for a shape, accounting for parent groups
    private static void GetAbsolutePin(Shape shape, out double absPinX, out double absPinY)
    {
        // Base pin values of the current shape
        double pinX = shape.XForm.PinX.Value;
        double pinY = shape.XForm.PinY.Value;

        // If the shape has a parent (i.e., it is part of a group), add the parent's absolute position
        if (shape.ParentShape != null && shape.ParentShape.ID != 0)
        {
            // Recursively obtain the parent's absolute pin
            GetAbsolutePin(shape.ParentShape, out double parentPinX, out double parentPinY);

            // Simple additive approach (ignores rotation/scaling of the parent for brevity)
            absPinX = parentPinX + pinX;
            absPinY = parentPinY + pinY;
        }
        else
        {
            // Top‑level shape: its pin is already absolute
            absPinX = pinX;
            absPinY = pinY;
        }
    }
}