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
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // EventData1 cell is not supported in Aspose.Diagram.
                        // According to the API, only EventDrop, EventDblClick, EventXFMod, and EventMultiDrop exist.
                        // We inform the user that EventData1 cannot be modified.
                        Console.WriteLine("EventData1 cell is not supported and cannot be modified.");
                        // If needed, you could modify supported event cells here, e.g.:
                        // shape.Event.EventDrop.Ufe.F = "YOUR_FORMULA";
                    }
                }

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