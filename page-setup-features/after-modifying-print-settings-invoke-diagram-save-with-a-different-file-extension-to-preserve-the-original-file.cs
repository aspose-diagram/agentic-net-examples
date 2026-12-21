using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (original diagram)
        string inputPath = "input.vsdx";
        // Output file with a different extension to preserve the original
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page (assumes at least one page exists)
                Page page = diagram.Pages[0];

                // Retrieve the print properties for the page
                PrintProps printProps = page.PageSheet.PrintProps;

                // Set page orientation to Landscape
                printProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;

                // Set scaling to 75% for both X and Y axes
                printProps.ScaleX.Value = 0.75;
                printProps.ScaleY.Value = 0.75;

                // Enable fit-to-sheet (OnPage) and define pages across/down
                printProps.OnPage.Value = BOOL.True;
                printProps.PagesX.Value = 1;
                printProps.PagesY.Value = 1;

                // Define page margins (values are in inches)
                printProps.PageTopMargin.Value = 0.5;
                printProps.PageBottomMargin.Value = 0.5;
                printProps.PageLeftMargin.Value = 0.5;
                printProps.PageRightMargin.Value = 0.5;

                // Save the modified diagram to a different format (PDF) to keep the original unchanged
                diagram.Save(outputPath, SaveFileFormat.Pdf);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}