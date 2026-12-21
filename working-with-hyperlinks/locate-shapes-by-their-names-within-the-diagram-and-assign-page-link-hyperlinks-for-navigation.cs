using System;
using System.IO;
using System.Collections.Generic;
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
                // Map shape names to target page names for navigation
                var navigationMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    { "ShapeA", "Page-2" },
                    { "ShapeB", "Page-3" }
                };

                // Iterate through all pages and shapes to locate target shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape's universal name is in the navigation map
                        if (navigationMap.TryGetValue(shape.NameU, out string targetPage))
                        {
                            // Create a new hyperlink that points to the target page
                            Hyperlink link = new Hyperlink();
                            // Internal link: no external address
                            link.Address.Value = "";
                            // SubAddress specifies the target page name
                            link.SubAddress.Value = targetPage;
                            // Tooltip description
                            link.Description.Value = $"Navigate to {targetPage}";
                            // Open in the same window
                            link.NewWindow.Value = BOOL.False;

                            // Add the hyperlink to the shape's collection
                            shape.Hyperlinks.Add(link);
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