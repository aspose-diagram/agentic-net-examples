using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram using a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Optional: perform a simple modification while preserving layout
                if (diagram.Pages.Count > 0)
                {
                    Aspose.Diagram.Page firstPage = diagram.Pages[0];
                    // Change the page name (layout remains unchanged)
                    firstPage.Name = "ModifiedPage";
                }

                // Save the diagram back to Visio format, preserving the original layout
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}