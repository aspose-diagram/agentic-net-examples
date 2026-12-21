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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page and one shape
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                var page = diagram.Pages[0];
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Access the first shape on the first page
                Shape shape = page.Shapes[0];

                // Set custom width and height for the shape's text block (in inches)
                shape.TextXForm.TxtWidth.Value = 2.5;   // custom width
                shape.TextXForm.TxtHeight.Value = 1.0;  // custom height

                // Retrieve the text block's bounding box information
                double txtWidth = shape.TextXForm.TxtWidth.Value;
                double txtHeight = shape.TextXForm.TxtHeight.Value;
                double txtPinX = shape.TextXForm.TxtPinX.Value;
                double txtPinY = shape.TextXForm.TxtPinY.Value;

                // Output the calculated bounding box details
                Console.WriteLine($"Text Block Bounding Box:");
                Console.WriteLine($"  Width : {txtWidth}");
                Console.WriteLine($"  Height: {txtHeight}");
                Console.WriteLine($"  PinX  : {txtPinX}");
                Console.WriteLine($"  PinY  : {txtPinY}");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}