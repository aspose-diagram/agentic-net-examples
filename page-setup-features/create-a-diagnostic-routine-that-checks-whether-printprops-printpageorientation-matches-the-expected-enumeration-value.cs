using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Expected page orientation value
        PrintPageOrientationValue expectedOrientation = PrintPageOrientationValue.Landscape;

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Retrieve the first page (index 0)
            Page page = diagram.Pages[0];

            // Get the actual print page orientation from the page's PrintProps
            PrintPageOrientationValue actualOrientation = page.PageSheet.PrintProps.PrintPageOrientation.Value;

            // Compare the actual orientation with the expected value
            if (actualOrientation == expectedOrientation)
            {
                Console.WriteLine($"Print page orientation matches expected value: {expectedOrientation}");
            }
            else
            {
                Console.WriteLine($"Mismatch in print page orientation. Expected: {expectedOrientation}, Actual: {actualOrientation}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}