using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output Visio file (macro‑enabled)
        string outputPath = "output.vsdm";

        try
        {
            // Load the diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // -----------------------------------------------------------------
                // Add a VBA module that contains the custom macro to be invoked.
                // -----------------------------------------------------------------
                int moduleIndex = diagram.VbaProject.Modules.Add(VbaModuleType.Procedural, "MacroModule");
                var vbaModule = diagram.VbaProject.Modules[moduleIndex];
                vbaModule.Codes = "Sub ShapeMouseEnter()\n    MsgBox \"Mouse entered shape\"\nEnd Sub";

                // -----------------------------------------------------------------
                // Iterate over all pages and shapes to assign an event formula.
                // The requested EventMouseEnter cell does not exist in Aspose.Diagram.
                // As a substitution, we use the supported EventDrop cell to call the macro.
                // -----------------------------------------------------------------
                foreach (Page page in diagram.Pages)
                {
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Assign the macro call to the EventDrop cell.
                        shape.Event.EventDrop.Ufe.F = "CALLTHIS(\"ShapeMouseEnter\")";
                    }
                }

                // Inform the user that EventMouseEnter is not supported and was substituted.
                Console.WriteLine("EventMouseEnter cell is not supported; EventDrop was used as a substitute.");

                // Save the modified diagram in a macro‑enabled format.
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}