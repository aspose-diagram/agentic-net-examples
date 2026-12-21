using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing a known page size.
        string inputPath = "sample.vsdx";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the sample file.
            Diagram diagram = new Diagram(inputPath);

            // Access the first page (index 0).
            Page page = diagram.Pages[0];

            // Retrieve the page width in inches.
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;

            // Expected width for the known sample file (in inches).
            double expectedWidth = 8.5; // Adjust this value to match the sample's actual width.

            // Verify that the retrieved width matches the expected value.
            if (Math.Abs(pageWidth - expectedWidth) > 0.001)
            {
                throw new Exception($"PageWidth mismatch. Expected {expectedWidth}, but got {pageWidth}.");
            }

            // If no exception was thrown, the test passed.
            Console.WriteLine("PageWidth test passed.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}