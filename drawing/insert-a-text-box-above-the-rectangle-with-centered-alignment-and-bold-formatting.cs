using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Assume we work with the first page.
            Page page = diagram.Pages[0];

            // Locate a rectangle shape on the page.
            Shape? rectangleShape = null;
            foreach (Shape shape in page.Shapes)
            {
                if (shape.Master != null && shape.Master.Name == "Rectangle")
                {
                    rectangleShape = shape;
                    break;
                }
            }

            // If no rectangle is found, fall back to the first shape.
            if (rectangleShape == null && page.Shapes.Count > 0)
            {
                rectangleShape = page.Shapes[0];
            }

            if (rectangleShape == null)
            {
                Console.Error.WriteLine("No shape found on the page to position the text box above.");
                return;
            }

            // Retrieve rectangle geometry.
            double rectPinX = rectangleShape.XForm.PinX.Value;
            double rectPinY = rectangleShape.XForm.PinY.Value;
            double rectWidth = rectangleShape.XForm.Width.Value;
            double rectHeight = rectangleShape.XForm.Height.Value;

            // Define text box size and position (above the rectangle).
            double textBoxWidth = rectWidth;
            double textBoxHeight = 0.5; // modest height for a single line of text.
            double offset = 0.2; // space between rectangle and text box.
            double textPinX = rectPinX;
            double textPinY = rectPinY + (rectHeight / 2) + (textBoxHeight / 2) + offset;

            // Insert the text box.
            Shape textShape = page.AddText(textPinX, textPinY, textBoxWidth, textBoxHeight, "Sample Text");

            // Ensure the text shape has at least one paragraph.
            if (textShape.Paras.Count > 0)
            {
                // Center the text horizontally.
                textShape.Paras[0].HorzAlign.Value = HorzAlignValue.Center;
                // Vertically center the text within the box.
                textShape.TextBlock.VerticalAlign.Value = VerticalAlignValue.Middle;
            }

            // Apply bold formatting to the text characters.
            if (textShape.Chars.Count > 0)
            {
                textShape.Chars[0].Style.Value = StyleValue.Bold;
            }

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}