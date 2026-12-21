using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare a stopwatch to measure total auto-spacing time
                Stopwatch totalStopwatch = Stopwatch.StartNew();

                // Counter for page numbering (Page.Index does not exist)
                int pageCounter = 1;

                // Iterate through each page and auto-space its shapes
                foreach (Page page in diagram.Pages)
                {
                    // Measure time per page
                    Stopwatch pageStopwatch = Stopwatch.StartNew();

                    // Configure auto-space options (example distances)
                    AutoSpaceOptions options = new AutoSpaceOptions();
                    options.DistanceInHorizontal = 0.5;
                    options.DistanceInVertical = 0.5;

                    // Perform auto-spacing on the page's shape collection
                    page.AutoSpaceShapes(page.Shapes, options);

                    pageStopwatch.Stop();
                    Console.WriteLine($"Page {pageCounter} auto-spaced in {pageStopwatch.ElapsedMilliseconds} ms");

                    pageCounter++;
                }

                totalStopwatch.Stop();
                Console.WriteLine($"Total auto-spacing time: {totalStopwatch.ElapsedMilliseconds} ms");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}