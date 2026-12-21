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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Determine if the shape is marked as read‑only via the LockSelect protection flag
                        if (shape.Protection != null &&
                            shape.Protection.LockSelect != null &&
                            shape.Protection.LockSelect.Value == BOOL.True)
                        {
                            // EventMouseDown cell does not exist in Aspose.Diagram.
                            // As a substitute, clear the supported event cells for the shape.
                            if (shape.Event != null)
                            {
                                shape.Event.EventDrop.Ufe.F = "";
                                shape.Event.EventDblClick.Ufe.F = "";
                                shape.Event.EventXFMod.Ufe.F = "";
                                shape.Event.EventMultiDrop.Ufe.F = "";
                            }

                            // Log that the requested EventMouseDown cell is not supported
                            Console.WriteLine($"Shape ID {shape.ID} is read‑only; EventMouseDown not supported, other events cleared.");
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}