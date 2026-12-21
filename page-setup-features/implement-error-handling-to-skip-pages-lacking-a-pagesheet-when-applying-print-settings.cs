using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;
using Aspose.Diagram.Saving;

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

        Diagram diagram;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Iterate through each page and apply print settings
        foreach (Page page in diagram.Pages)
        {
            try
            {
                // Skip pages without a PageSheet
                if (page.PageSheet == null)
                {
                    Console.Error.WriteLine($"Page \"{page.Name}\" has no PageSheet, skipping.");
                    continue;
                }

                // Set page orientation to Landscape
                page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;

                // Set margins (in inches)
                page.PageSheet.PrintProps.PageLeftMargin.Value = 0.5;
                page.PageSheet.PrintProps.PageRightMargin.Value = 0.5;
                page.PageSheet.PrintProps.PageTopMargin.Value = 0.5;
                page.PageSheet.PrintProps.PageBottomMargin.Value = 0.5;

                // Set scaling factors
                page.PageSheet.PrintProps.ScaleX.Value = 1.0;
                page.PageSheet.PrintProps.ScaleY.Value = 1.0;

                // Enable printing of the page
                page.PageSheet.PrintProps.OnPage.Value = BOOL.True;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing page \"{page.Name}\": {ex.Message}");
                // Continue with next page
            }
        }

        // Save the updated diagram
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}