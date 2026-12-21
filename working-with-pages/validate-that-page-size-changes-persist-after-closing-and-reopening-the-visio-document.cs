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

        // Desired new page dimensions (in inches)
        double newWidth = 8.27;   // A4 width
        double newHeight = 11.69; // A4 height

        try
        {
            // Load the original diagram
            Diagram diagram = new Diagram(inputPath);

            // Change size of the first page
            if (diagram.Pages.Count > 0)
            {
                Page page = diagram.Pages[0];
                page.PageSheet.PageProps.PageWidth.Value = newWidth;
                page.PageSheet.PageProps.PageHeight.Value = newHeight;
            }
            else
            {
                Console.Error.WriteLine("Diagram contains no pages.");
                return;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during modification and save: {ex.Message}");
            return;
        }

        try
        {
            // Re-open the saved diagram to verify persistence
            Diagram reopenedDiagram = new Diagram(outputPath);

            // Retrieve the first page dimensions
            if (reopenedDiagram.Pages.Count > 0)
            {
                Page reopenedPage = reopenedDiagram.Pages[0];
                double savedWidth = reopenedPage.PageSheet.PageProps.PageWidth.Value;
                double savedHeight = reopenedPage.PageSheet.PageProps.PageHeight.Value;

                // Validate that the dimensions match the expected values
                const double tolerance = 0.001;
                bool widthMatches = Math.Abs(savedWidth - newWidth) < tolerance;
                bool heightMatches = Math.Abs(savedHeight - newHeight) < tolerance;

                if (widthMatches && heightMatches)
                {
                    Console.WriteLine("Page size change persisted successfully.");
                }
                else
                {
                    throw new Exception($"Page size mismatch after reload. Expected ({newWidth}, {newHeight}), got ({savedWidth}, {savedHeight}).");
                }
            }
            else
            {
                Console.Error.WriteLine("Reopened diagram contains no pages.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during verification: {ex.Message}");
        }
    }
}