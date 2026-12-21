using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing a diamond shape.
        string inputPath = "input.vsdx";
        // Output image after resizing.
        string outputPath = "output.png";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                Shape? diamondShape = null;

                // Search for a shape whose master name is "Diamond".
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Master != null && shape.Master.Name == "Diamond")
                        {
                            diamondShape = shape;
                            break;
                        }
                    }
                    if (diamondShape != null) break;
                }

                if (diamondShape == null)
                {
                    Console.Error.WriteLine("Diamond shape not found in the diagram.");
                    return;
                }

                // Lock the aspect ratio to preserve proportions during resizing.
                diamondShape.Protection.LockAspect.Value = BOOL.True;

                // Define the new size (in inches). Width and height are set to the same value
                // to keep the shape square, respecting the locked aspect ratio.
                double newSize = 2.0; // Example size.
                diamondShape.XForm.Width.Value = newSize;
                diamondShape.XForm.Height.Value = newSize;

                // Save the modified diagram as a PNG image.
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                diagram.Save(outputPath, saveOptions);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}