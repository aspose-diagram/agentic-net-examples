using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Expected print settings
        PrintPageOrientationValue expectedOrientation = PrintPageOrientationValue.Landscape;
        double expectedScale = 0.75; // 75% scaling

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page and validate PrintProps
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Access the PrintProps of the page
                PrintProps printProps = page.PageSheet.PrintProps;

                // Validate orientation
                if (printProps.PrintPageOrientation.Value != expectedOrientation)
                {
                    Console.Error.WriteLine($"Page ID {page.ID} orientation mismatch. Expected: {expectedOrientation}, Actual: {printProps.PrintPageOrientation.Value}");
                }

                // Validate scaling factors (both X and Y should match)
                bool scaleXMatch = Math.Abs(printProps.ScaleX.Value - expectedScale) < 0.0001;
                bool scaleYMatch = Math.Abs(printProps.ScaleY.Value - expectedScale) < 0.0001;

                if (!scaleXMatch || !scaleYMatch)
                {
                    Console.Error.WriteLine($"Page ID {page.ID} scaling mismatch. Expected: {expectedScale}, Actual X: {printProps.ScaleX.Value}, Y: {printProps.ScaleY.Value}");
                }
            }

            Console.WriteLine("PrintProps validation completed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}