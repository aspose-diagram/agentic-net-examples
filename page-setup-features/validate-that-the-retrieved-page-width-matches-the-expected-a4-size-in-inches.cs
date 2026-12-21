using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Retrieve the first page
            Page page = diagram.Pages[0];

            // Get the page width in inches
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;

            // Expected A4 width in inches
            double expectedWidth = 8.27;

            // Compare with a small tolerance
            double tolerance = 0.01;
            if (Math.Abs(pageWidth - expectedWidth) > tolerance)
            {
                throw new Exception($"Page width validation failed. Actual: {pageWidth} inches, Expected: {expectedWidth} inches.");
            }

            // Validation succeeded
            Console.WriteLine($"Page width validation succeeded. Width: {pageWidth} inches matches expected A4 width.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}