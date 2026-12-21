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
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Ensure the page has at least one shape
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Retrieve the first shape on the page
                Shape shape = page.Shapes[0];

                // Position the text at the bottom of the shape
                // TxtLocPinY defines the local pin position; set it to the text block height
                shape.TextXForm.TxtLocPinY.Value = shape.TextXForm.TxtHeight.Value;
                // TxtPinY defines the origin of the text block; set it to 0 (bottom)
                shape.TextXForm.TxtPinY.Value = 0;

                // Set text orientation angle (0 radians = no rotation)
                shape.TextXForm.TxtAngle.Value = 0;

                // Adjust bottom margin of the text block (e.g., 4 points)
                DoubleValue bottomMargin = new DoubleValue(4, MeasureConst.PT);
                shape.TextBlock.BottomMargin = bottomMargin;

                // Refresh shape data to apply changes
                shape.RefreshData();

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}