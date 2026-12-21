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
                // Define margin value: 20 points = 20/72 inches
                double marginInches = 20.0 / 72.0;

                // Apply margins to every page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    page.PageSheet.PrintProps.PageTopMargin.Value = marginInches;
                    page.PageSheet.PrintProps.PageBottomMargin.Value = marginInches;
                    page.PageSheet.PrintProps.PageLeftMargin.Value = marginInches;
                    page.PageSheet.PrintProps.PageRightMargin.Value = marginInches;
                }

                // Draw a simple rectangle shape on the first page
                // Use the first page (index 0)
                Page firstPage = diagram.Pages[0];

                // AddShape returns a long ID; retrieve the Shape object to set its size
                long shapeId = firstPage.AddShape(1.0, 1.0, "Rectangle", false);
                Shape shape = firstPage.Shapes.GetShape(shapeId);
                shape.XForm.Width.Value = 2.0;   // Width in inches
                shape.XForm.Height.Value = 1.0;  // Height in inches

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}