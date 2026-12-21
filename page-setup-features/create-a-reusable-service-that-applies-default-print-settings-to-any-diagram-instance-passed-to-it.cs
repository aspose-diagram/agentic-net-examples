using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;
using Aspose.Diagram.Saving;

class PrintSettingsService
{
    // Applies a set of default print settings to all pages of the diagram.
    public static void ApplyDefaultPrintSettings(Diagram diagram)
    {
        try
        {
            // Iterate through each page and configure its PrintProps.
            foreach (Page page in diagram.Pages)
            {
                // Access the PrintProps collection for the current page.
                PrintProps printProps = page.PageSheet.PrintProps;

                // Set orientation to Portrait.
                printProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;

                // Set scaling to 100% (no scaling).
                printProps.ScaleX.Value = 1.0;
                printProps.ScaleY.Value = 1.0;

                // Enable "Fit to sheet" mode.
                printProps.OnPage.Value = BOOL.True;

                // Define page margins (in inches).
                printProps.PageLeftMargin.Value = 0.5;
                printProps.PageRightMargin.Value = 0.5;
                printProps.PageTopMargin.Value = 0.5;
                printProps.PageBottomMargin.Value = 0.5;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error applying print settings: {ex.Message}");
            throw;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block to ensure proper disposal.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Apply default print settings via the reusable service.
                PrintSettingsService.ApplyDefaultPrintSettings(diagram);

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}