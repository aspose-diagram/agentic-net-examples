using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file after hyperlink removal
        string outputPath = "output.vsdx";
        // Index of the page to process (0‑based)
        int pageIndex = 0;

        // Verify the input file exists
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
                // Validate the requested page index
                if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
                {
                    Console.Error.WriteLine($"Invalid page index: {pageIndex}");
                    return;
                }

                // Get the target page
                Page page = diagram.Pages[pageIndex];

                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // If the shape has hyperlinks, remove them all
                    if (shape.Hyperlinks != null)
                    {
                        // Remove hyperlinks one by one
                        while (shape.Hyperlinks.Count > 0)
                        {
                            shape.Hyperlinks.RemoveAt(0);
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}