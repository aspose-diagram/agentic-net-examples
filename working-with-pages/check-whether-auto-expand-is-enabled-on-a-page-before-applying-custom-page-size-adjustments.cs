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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Check if auto‑expand is enabled for the current page
                bool isAutoExpandEnabled = page.PageSheet.PageProps.DrawingResizeType.Value == DrawingResizeTypeValue.Automatically;
                Console.WriteLine($"Page \"{page.Name}\" auto‑expand enabled: {isAutoExpandEnabled}");

                // If auto‑expand is enabled, disable it before changing page size
                if (isAutoExpandEnabled)
                {
                    page.PageSheet.PageProps.DrawingResizeType.Value = DrawingResizeTypeValue.NotAutomatically;
                }

                // Apply custom page size adjustments (example: 10 inches width, 8 inches height)
                page.PageSheet.PageProps.PageWidth.Value = 10.0;
                page.PageSheet.PageProps.PageHeight.Value = 8.0;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}