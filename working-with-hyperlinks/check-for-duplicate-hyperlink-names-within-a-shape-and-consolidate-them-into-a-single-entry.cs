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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has a Hyperlinks collection
                    if (shape.Hyperlinks == null || shape.Hyperlinks.Count <= 1)
                        continue;

                    // Track unique hyperlink names
                    var seenNames = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    // Iterate backwards to safely remove duplicates
                    for (int i = shape.Hyperlinks.Count - 1; i >= 0; i--)
                    {
                        Hyperlink link = shape.Hyperlinks[i];
                        string name = link.Name ?? string.Empty;

                        if (seenNames.Contains(name))
                        {
                            // Duplicate found – remove it
                            shape.Hyperlinks.RemoveAt(i);
                        }
                        else
                        {
                            // First occurrence – keep it
                            seenNames.Add(name);
                        }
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