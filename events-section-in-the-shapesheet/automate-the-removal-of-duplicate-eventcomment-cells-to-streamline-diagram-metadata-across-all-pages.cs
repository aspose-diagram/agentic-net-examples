using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Access the supported event cells
                        var eventDrop = shape.Event?.EventDrop?.Ufe?.F;
                        var eventDblClick = shape.Event?.EventDblClick?.Ufe?.F;
                        var eventXFMod = shape.Event?.EventXFMod?.Ufe?.F;
                        var eventMultiDrop = shape.Event?.EventMultiDrop?.Ufe?.F;

                        // The EventComment cell is not supported in Aspose.Diagram.
                        // Therefore, duplicate removal for EventComment cannot be performed.
                        Console.WriteLine("EventComment cell is not supported and cannot be processed.");
                    }
                }

                // Save the (potentially unchanged) diagram to the output path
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