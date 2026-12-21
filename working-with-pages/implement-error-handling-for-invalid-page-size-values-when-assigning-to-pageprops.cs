using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Desired page dimensions (in inches). Adjust as needed.
        double newPageWidth = 11.0;
        double newPageHeight = 8.5;

        // Validate page size values before applying them.
        if (newPageWidth <= 0 || newPageHeight <= 0)
        {
            Console.Error.WriteLine("Invalid page size values. Width and height must be positive numbers.");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page to modify.
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages to modify.");
                return;
            }

            // Modify the size of the first page.
            Page page = diagram.Pages[0];
            page.PageSheet.PageProps.PageWidth.Value = newPageWidth;
            page.PageSheet.PageProps.PageHeight.Value = newPageHeight;

            // Save the updated diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any unexpected errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}