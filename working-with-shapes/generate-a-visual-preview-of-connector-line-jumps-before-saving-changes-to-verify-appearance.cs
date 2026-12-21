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
        string previewPath = "preview.png";
        string outputPath = "output.vsdx";

        // Verify that the input diagram exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes to modify connector line jumps.
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Process only 1-D dynamic connector shapes.
                    if (shape.OneD && shape.Master != null && shape.Master.Name == "Dynamic connector")
                    {
                        // Ensure the layout object is available.
                        if (shape.Layout != null)
                        {
                            // Set the line jump style to Arc for visual preview.
                            shape.Layout.ConLineJumpStyle.Value = ConLineJumpStyleValue.Arc;
                        }
                    }
                }
            }

            // Save a visual preview of the diagram as a PNG image.
            ImageSaveOptions previewOptions = new ImageSaveOptions(SaveFileFormat.Png);
            diagram.Save(previewPath, previewOptions);
            Console.WriteLine($"Preview image saved to: {previewPath}");

            // Save the modified diagram back to VSDX format.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Modified diagram saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}