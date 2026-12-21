using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page and one shape
                if (diagram.Pages.Count == 0 || diagram.Pages[0].Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages or shapes.");
                    return;
                }

                // Get the first shape on the first page
                Shape shape = diagram.Pages[0].Shapes[0];

                // Reset text block margins to default (0 inches)
                DoubleValue zeroMargin = new DoubleValue(0, MeasureConst.IN);
                shape.TextBlock.LeftMargin = zeroMargin;
                shape.TextBlock.RightMargin = zeroMargin;
                shape.TextBlock.TopMargin = zeroMargin;
                shape.TextBlock.BottomMargin = zeroMargin;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}