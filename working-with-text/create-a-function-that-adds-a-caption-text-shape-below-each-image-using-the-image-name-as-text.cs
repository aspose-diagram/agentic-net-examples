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

        Diagram diagram;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Iterate through all pages and shapes to find image (foreign) shapes
        foreach (Page page in diagram.Pages)
        {
            // Collect shapes to process to avoid modifying collection while iterating
            var foreignShapes = new System.Collections.Generic.List<Shape>();
            foreach (Shape shape in page.Shapes)
            {
                if (shape.Type == TypeValue.Foreign)
                {
                    foreignShapes.Add(shape);
                }
            }

            // Add a caption below each image shape
            foreach (Shape imgShape in foreignShapes)
            {
                try
                {
                    // Retrieve geometry of the image shape
                    double pinX = imgShape.XForm.PinX.Value;
                    double pinY = imgShape.XForm.PinY.Value;
                    double width = imgShape.XForm.Width.Value;
                    double height = imgShape.XForm.Height.Value;

                    // Determine caption position (below the image)
                    double offset = 0.2; // small gap between image and caption
                    double captionPinY = pinY - (height / 2) - offset;
                    double captionHeight = 0.3; // reasonable height for a single line of text

                    // Use the shape's name as the caption text (image file name)
                    string captionText = imgShape.Name ?? string.Empty;

                    // Add the text shape to the page
                    page.AddText(pinX, captionPinY, width, captionHeight, captionText);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to add caption for shape ID {imgShape.ID}: {ex.Message}");
                }
            }
        }

        try
        {
            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}