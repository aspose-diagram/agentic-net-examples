using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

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
                // Manual page counter because Page does not have an Index property
                int pageNumber = 0;

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    pageNumber++;

                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Log basic shape identification
                        Console.WriteLine($"Page {pageNumber}, Shape ID: {shape.ID}, NameU: {shape.NameU}");

                        // PresetThemeVariant is write‑only; it cannot be read back.
                        // Log a diagnostic message indicating this limitation.
                        Console.WriteLine("  PresetThemeVariant: [write‑only, cannot be read]");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}