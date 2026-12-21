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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has a TextXForm section
                    if (shape.TextXForm == null)
                        continue;

                    // Set text orientation to 0 degrees (horizontal)
                    shape.TextXForm.TxtAngle.Value = 0;

                    // Align text to the left side of the shape
                    // TxtLocPinX is set to the text block width
                    shape.TextXForm.TxtLocPinX.Value = shape.TextXForm.TxtWidth.Value;
                    // TxtPinX is set to 0 (left edge)
                    shape.TextXForm.TxtPinX.Value = 0;
                }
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