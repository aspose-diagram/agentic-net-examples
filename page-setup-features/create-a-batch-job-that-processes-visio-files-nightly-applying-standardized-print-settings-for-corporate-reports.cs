using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Input and output folder paths
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string filePath in visioFiles)
        {
            try
            {
                // Load the diagram
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Apply standardized print settings to each page
                    foreach (Page page in diagram.Pages)
                    {
                        // Set orientation to Landscape
                        page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;

                        // Set scaling to 75%
                        page.PageSheet.PrintProps.ScaleX.Value = 0.75;
                        page.PageSheet.PrintProps.ScaleY.Value = 0.75;

                        // Fit to a single sheet
                        page.PageSheet.PrintProps.OnPage.Value = BOOL.True;
                        page.PageSheet.PrintProps.PagesX.Value = 1;
                        page.PageSheet.PrintProps.PagesY.Value = 1;

                        // Set margins (0.5 inch = 36 points)
                        page.PageSheet.PrintProps.PageTopMargin.Value = 36;
                        page.PageSheet.PrintProps.PageBottomMargin.Value = 36;
                        page.PageSheet.PrintProps.PageLeftMargin.Value = 36;
                        page.PageSheet.PrintProps.PageRightMargin.Value = 36;
                    }

                    // Determine output PDF path
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
                    string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

                    // Save the diagram as PDF with the applied print settings
                    diagram.Save(outputPath, SaveFileFormat.Pdf);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}