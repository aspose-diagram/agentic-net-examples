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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Ensure there are at least two shapes to copy formatting between
                if (page.Shapes.Count < 2)
                {
                    Console.Error.WriteLine("The page does not contain enough shapes to perform the copy.");
                    return;
                }

                // Retrieve the source and target shapes (first two shapes on the page)
                Shape sourceShape = page.Shapes.GetShape(page.Shapes[0].ID);
                Shape targetShape = page.Shapes.GetShape(page.Shapes[1].ID);

                // Copy TextBlock formatting from source to target
                // Left margin
                targetShape.TextBlock.LeftMargin.Value = sourceShape.TextBlock.LeftMargin.Value;
                // Right margin
                targetShape.TextBlock.RightMargin.Value = sourceShape.TextBlock.RightMargin.Value;
                // Top margin
                targetShape.TextBlock.TopMargin.Value = sourceShape.TextBlock.TopMargin.Value;
                // Bottom margin
                targetShape.TextBlock.BottomMargin.Value = sourceShape.TextBlock.BottomMargin.Value;
                // Text direction
                targetShape.TextBlock.TextDirection.Value = sourceShape.TextBlock.TextDirection.Value;
                // Vertical alignment
                targetShape.TextBlock.VerticalAlign.Value = sourceShape.TextBlock.VerticalAlign.Value;
                // Background color (uses Ufe.F string format)
                targetShape.TextBlock.TextBkgnd.Ufe.F = sourceShape.TextBlock.TextBkgnd.Ufe.F;
                // Background transparency
                targetShape.TextBlock.TextBkgndTrans.Value = sourceShape.TextBlock.TextBkgndTrans.Value;
                // Default tab stop
                targetShape.TextBlock.DefaultTabStop.Value = sourceShape.TextBlock.DefaultTabStop.Value;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}