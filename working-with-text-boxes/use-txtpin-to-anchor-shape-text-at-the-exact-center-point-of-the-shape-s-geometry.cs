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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Work on the active page (first page)
            Page page = diagram.ActivePage;

            // Iterate over all shapes on the page
            foreach (Shape shape in page.Shapes)
            {
                // Ensure the shape has a text block (skip if no text)
                if (string.IsNullOrWhiteSpace(shape.Text.Value.ToString()))
                    continue;

                // Set text block size to match shape size
                shape.TextXForm.TxtWidth.Value = shape.XForm.Width.Value;
                shape.TextXForm.TxtHeight.Value = shape.XForm.Height.Value;

                // Position the text block's origin at the shape's center (PinX, PinY)
                shape.TextXForm.TxtPinX.Value = shape.XForm.PinX.Value;
                shape.TextXForm.TxtPinY.Value = shape.XForm.PinY.Value;

                // Set the local pin of the text block to its center
                shape.TextXForm.TxtLocPinX.Value = shape.TextXForm.TxtWidth.Value / 2.0;
                shape.TextXForm.TxtLocPinY.Value = shape.TextXForm.TxtHeight.Value / 2.0;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}