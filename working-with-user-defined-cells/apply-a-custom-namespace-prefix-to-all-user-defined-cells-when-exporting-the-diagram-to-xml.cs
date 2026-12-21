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

        // Output Visio XML file (VDX format)
        string outputPath = "output.vsdx";

        // Custom namespace prefix to apply to all user-defined cells
        string customPrefix = "MyNS";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Iterate through all user-defined cells of the shape
                        foreach (User userCell in shape.Users)
                        {
                            // Preserve the original cell name (without any existing prefix)
                            string originalName = userCell.NameU;
                            // If the original name already contains a dot, take the part after the dot
                            int dotIndex = originalName.IndexOf('.');
                            string cellBaseName = dotIndex >= 0 ? originalName.Substring(dotIndex + 1) : originalName;
                            // Apply the custom namespace prefix
                            userCell.NameU = $"{customPrefix}.{cellBaseName}";
                        }
                    }
                }

                // Save the modified diagram as XML (VDX)
                diagram.Save(outputPath, SaveFileFormat.Vdx);
            }

            Console.WriteLine($"Diagram exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}