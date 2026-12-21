using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output CSV file
        string outputCsvPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare CSV writer
                using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
                {
                    // Write CSV header
                    writer.WriteLine("PageIndex,Orientation,ScaleX,ScaleY");

                    // Iterate through pages
                    for (int i = 0; i < diagram.Pages.Count; i++)
                    {
                        Page page = diagram.Pages[i];

                        // Retrieve orientation (Landscape/Portrait/SameAsPrinter)
                        // PrintPageOrientationValue is not nullable, so use direct access
                        string orientation = page.PageSheet.PrintProps.PrintPageOrientation.Value.ToString();

                        // Retrieve scaling factors (default to 1.0 if not set)
                        // ScaleX and ScaleY are DoubleValue types; use their Value property directly
                        double scaleX = page.PageSheet.PrintProps.ScaleX.Value;
                        double scaleY = page.PageSheet.PrintProps.ScaleY.Value;

                        // Write CSV line for the current page
                        writer.WriteLine($"{i},{orientation},{scaleX},{scaleY}");
                    }
                }

                Console.WriteLine($"CSV report generated at: {outputCsvPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
