using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing.Text;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output SVG file path for the selected shape
        string outputSvgPath = "output.svg";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Find the first non-deleted shape on the page
            Shape targetShape = null;
            foreach (Shape shp in page.Shapes)
            {
                if (shp.Del == BOOL.False)
                {
                    targetShape = shp;
                    break;
                }
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine("No visible shape found on the first page.");
                return;
            }

            // Export the selected shape to SVG
            SVGSaveOptions svgOptions = new SVGSaveOptions();
            targetShape.ToSvg(outputSvgPath, svgOptions);
            Console.WriteLine($"Shape exported to SVG: {outputSvgPath}");

            // Verify that the shape's text elements retain original fonts
            // Collect distinct font names used in the shape's characters
            HashSet<string> usedFonts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < targetShape.Chars.Count; i++)
            {
                // Each character may have a FontName cell; ensure it is not null
                string fontName = targetShape.Chars[i].FontName?.Value;
                if (!string.IsNullOrEmpty(fontName))
                {
                    usedFonts.Add(fontName);
                }
            }

            // Enumerate installed system fonts using Aspose.Drawing.Text
            InstalledFontCollection installedFonts = new InstalledFontCollection();
            HashSet<string> installedFontNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var family in installedFonts.Families)
            {
                installedFontNames.Add(family.Name);
            }

            // Check each used font against installed fonts
            bool allFontsAvailable = true;
            foreach (string font in usedFonts)
            {
                if (!installedFontNames.Contains(font))
                {
                    Console.Error.WriteLine($"Font used in shape not installed on system: {font}");
                    allFontsAvailable = false;
                }
            }

            if (allFontsAvailable)
            {
                Console.WriteLine("All fonts used in the shape are installed on the system.");
            }
            else
            {
                Console.Error.WriteLine("One or more fonts used in the shape are missing from the system.");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}