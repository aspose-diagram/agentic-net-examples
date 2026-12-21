using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing a triangle shape.
        string inputPath = "input.vsdx";
        // Output PNG file after moving the triangle.
        string outputPath = "output.png";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page of the diagram.
                Page page = diagram.Pages[0];

                // Retrieve the first shape on the page (assumed to be the triangle).
                Shape triangleShape = null;
                foreach (Shape s in page.Shapes)
                {
                    triangleShape = s;
                    break;
                }

                if (triangleShape == null)
                {
                    Console.Error.WriteLine("No shape found on the first page.");
                    return;
                }

                // Move the triangle to the specified coordinates (200, 150).
                triangleShape.XForm.PinX.Value = 200;
                triangleShape.XForm.PinY.Value = 150;

                // Prepare PNG save options.
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);

                // Save the modified diagram as a PNG image.
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}