using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output text file path for logging EventDrop values
        string outputPath = "events.txt";

        // Verify that the input file exists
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
                // Prepare the writer for the output log file
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    // Iterate through all pages
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through all shapes on the current page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip logically deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Ensure the shape has an Event section
                            if (shape.Event == null)
                                continue;

                            // Retrieve the EventDrop formula (Ufe.F)
                            string eventDropFormula = shape.Event.EventDrop?.Ufe?.F ?? string.Empty;

                            // Log the shape ID and its EventDrop value
                            writer.WriteLine($"Shape ID {shape.ID}: {eventDropFormula}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}