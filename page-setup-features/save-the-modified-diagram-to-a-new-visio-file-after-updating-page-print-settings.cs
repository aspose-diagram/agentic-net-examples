using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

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
                // Iterate over each page to update print settings
                foreach (Page page in diagram.Pages)
                {
                    // Set scaling factors (1 = 100%)
                    page.PageSheet.PrintProps.ScaleX.Value = 1.0;
                    page.PageSheet.PrintProps.ScaleY.Value = 1.0;

                    // Set page margins (in inches)
                    page.PageSheet.PrintProps.PageLeftMargin.Value = 0.5;
                    page.PageSheet.PrintProps.PageRightMargin.Value = 0.5;
                    page.PageSheet.PrintProps.PageTopMargin.Value = 0.5;
                    page.PageSheet.PrintProps.PageBottomMargin.Value = 0.5;

                    // Example: set orientation to landscape by swapping width/height if needed
                    // (Visio uses the page size; here we ensure width >= height)
                    double width = page.PageSheet.PageProps.PageWidth.Value;
                    double height = page.PageSheet.PageProps.PageHeight.Value;
                    if (height > width)
                    {
                        page.PageSheet.PageProps.PageWidth.Value = height;
                        page.PageSheet.PageProps.PageHeight.Value = width;
                    }
                }

                // Save the modified diagram to a new Visio file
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