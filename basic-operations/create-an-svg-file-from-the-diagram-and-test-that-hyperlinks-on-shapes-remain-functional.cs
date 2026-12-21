using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output SVG file path
        string outputPath = "output.svg";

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
                // Prepare SVG save options
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                svgOptions.SaveFormat = SaveFileFormat.Svg; // Specify SVG format
                svgOptions.PageIndex = 0; // Export starting from the first page
                // svgOptions.PageCount = diagram.Pages.Count; // Removed: PageCount property not available in this version

                // Export the diagram to SVG
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during SVG export: {ex.Message}");
            return;
        }

        // Verify that the SVG file was created
        if (!File.Exists(outputPath))
        {
            Console.Error.WriteLine($"Failed to create SVG file: {outputPath}");
            return;
        }

        try
        {
            // Read the SVG content as text
            string svgContent = File.ReadAllText(outputPath);

            // Simple test: check if any hyperlink (href) is present in the SVG
            if (svgContent.Contains("href", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Hyperlink test passed: SVG contains hyperlink elements.");
            }
            else
            {
                Console.Error.WriteLine("Hyperlink test failed: No hyperlink elements found in the SVG.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during hyperlink verification: {ex.Message}");
        }
    }
}
