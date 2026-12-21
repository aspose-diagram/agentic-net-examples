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

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes (they are already marked for deletion)
                    if (shape.Del == BOOL.True)
                    {
                        // Remove all custom properties associated with the deleted shape
                        shape.Props.Clear();

                        // Optionally, also clear user‑defined cells if they represent related custom data
                        shape.Users.Clear();

                        // Note: EventShapeDeleted cell does not exist in Aspose.Diagram.
                        // As an alternative, we set the EventDrop cell to a placeholder formula
                        // indicating a cleanup routine. This does not execute automatically
                        // but demonstrates how an event cell could be configured.
                        shape.Event.EventDrop.Ufe.F = "\"CleanupRoutine\"";
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}