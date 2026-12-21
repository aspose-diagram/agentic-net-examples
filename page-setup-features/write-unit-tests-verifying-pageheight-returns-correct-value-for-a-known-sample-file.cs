using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing a known page height.
        string inputPath = "sample.vsdx";

        // Verify the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Expected page height for the sample file (in inches).
        // Adjust this value to match the actual height of the sample document.
        double expectedPageHeight = 11.0;

        try
        {
            // Load the diagram from the specified file.
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram contains at least one page.
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram does not contain any pages.");
                return;
            }

            // Retrieve the height of the first page using the correct property path.
            Page firstPage = diagram.Pages[0];
            double actualPageHeight = firstPage.PageSheet.PageProps.PageHeight.Value;

            // Compare the actual height with the expected value using a tolerance.
            double tolerance = 0.001; // inches
            if (Math.Abs(actualPageHeight - expectedPageHeight) > tolerance)
            {
                // Report mismatch and abort.
                throw new Exception($"PageHeight verification failed. Expected: {expectedPageHeight}, Actual: {actualPageHeight}");
            }

            // If we reach this point, the verification succeeded.
            Console.WriteLine($"PageHeight verification passed. Height: {actualPageHeight}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}