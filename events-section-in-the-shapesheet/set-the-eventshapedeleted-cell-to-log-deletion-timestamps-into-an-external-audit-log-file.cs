using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output Visio diagram path (saved unchanged)
        string outputPath = "output.vsdx";
        // Audit log file path
        string auditLogPath = "audit.log";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Attempt to write a note to the audit log about the unsupported event cell
        try
        {
            using (StreamWriter logWriter = new StreamWriter(auditLogPath, append: true))
            {
                logWriter.WriteLine($"[{DateTime.Now}] Attempted to set EventShapeDeleted cell – not supported in Aspose.Diagram API.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing to audit log: {ex.Message}");
            // Continue execution even if logging fails
        }

        // Load the diagram and set a placeholder formula in a supported event cell
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // The EventShapeDeleted cell does not exist.
                        // Use the closest supported event (EventDrop) as a placeholder.
                        // This formula is illustrative; actual external logging cannot be performed via Visio formulas.
                        shape.Event.EventDrop.Ufe.F = "LOG(\"Shape deleted at \" & NOW())";
                    }
                }

                // Save the diagram (unchanged except for the placeholder formula)
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}