using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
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
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape contains any text
                        if (shape.Text != null && !string.IsNullOrWhiteSpace(shape.Text.Value.Text))
                        {
                            Console.WriteLine($"Page: {page.Name}, Shape ID: {shape.ID}, Shape Name: {shape.Name}");

                            // Iterate through each character run to extract font metadata
                            for (int i = 0; i < shape.Chars.Count; i++)
                            {
                                Aspose.Diagram.Char ch = shape.Chars[i];

                                // Retrieve font family name (may be empty if not set)
                                string fontName = ch.FontName?.Value ?? string.Empty;

                                // Retrieve font style (bitmask enum). If not set, default to empty string.
                                string fontStyle = ch.Style?.Value.ToString() ?? string.Empty;

                                // Font version information is not exposed by Aspose.Diagram.Char; use placeholder.
                                string fontVersion = "N/A";

                                Console.WriteLine($"  Char {i + 1}: FontName = {fontName}, FontStyle = {fontStyle}, FontVersion = {fontVersion}");
                            }
                        }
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