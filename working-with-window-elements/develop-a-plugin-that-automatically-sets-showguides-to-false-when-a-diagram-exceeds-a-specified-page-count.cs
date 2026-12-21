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

        // Page count threshold after which guides should be hidden
        int pageCountThreshold = 10;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Determine the total number of pages in the diagram
                int pageCount = diagram.Pages.Count;

                // If the page count exceeds the threshold, hide the guides
                if (pageCount > pageCountThreshold)
                {
                    // Iterate through all windows and set ShowGuides to FALSE
                    foreach (Window window in diagram.Windows)
                    {
                        window.ShowGuides = BOOL.False;
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}