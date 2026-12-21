using System;
using System.IO;
using Aspose.Diagram;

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

        // Output Visio file
        string outputPath = "output.vsdx";

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            bool hyperlinkAdded = false;

            // Iterate through all pages and shapes to find a suitable shape
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Add hyperlink to the first non‑deleted shape (treated as the themed shape)
                    Hyperlink link = new Hyperlink();
                    link.Name = "DocumentationLink";
                    link.Address.Value = "https://example.com/docs";
                    link.Description.Value = "Open documentation";
                    // Open in a new window/tab
                    link.NewWindow.Value = BOOL.True;

                    // Add the hyperlink to the shape's collection
                    shape.Hyperlinks.Add(link);

                    hyperlinkAdded = true;
                    break; // Exit inner loop after adding
                }

                if (hyperlinkAdded)
                    break; // Exit outer loop once hyperlink is set
            }

            if (!hyperlinkAdded)
            {
                Console.Error.WriteLine("No suitable shape found to add a hyperlink.");
                return;
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}