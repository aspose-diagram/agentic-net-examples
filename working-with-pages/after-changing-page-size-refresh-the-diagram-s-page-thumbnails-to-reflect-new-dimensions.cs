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
                // Iterate over each page to change its size
                foreach (Page page in diagram.Pages)
                {
                    // Set new page width and height (example values)
                    page.PageSheet.PageProps.PageWidth.Value = 20.0;   // width in inches
                    page.PageSheet.PageProps.PageHeight.Value = 15.0; // height in inches
                }

                // TODO: Refresh the diagram’s page thumbnails to reflect the new dimensions.
                // The appropriate API method for refreshing thumbnails is not identified in the current documentation.

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}