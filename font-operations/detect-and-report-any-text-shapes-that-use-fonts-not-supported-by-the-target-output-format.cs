using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Diagram;
using Aspose.Drawing.Text;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Retrieve installed system fonts using Aspose.Drawing.Text
            InstalledFontCollection installedFontCollection = new InstalledFontCollection();
            HashSet<string> installedFontNames = new HashSet<string>(
                installedFontCollection.Families.Select(f => f.Name),
                StringComparer.OrdinalIgnoreCase);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Get the plain text of the shape; skip if empty
                    string shapeText = shape.Text?.Value?.Text;
                    if (string.IsNullOrWhiteSpace(shapeText))
                        continue;

                    // Collect unique font names used by the shape's characters
                    HashSet<string> shapeFonts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < shape.Chars.Count; i++)
                    {
                        string fontName = shape.Chars[i].FontName?.Value;
                        if (!string.IsNullOrEmpty(fontName))
                            shapeFonts.Add(fontName);
                    }

                    // Report any fonts that are not installed on the system
                    foreach (string font in shapeFonts)
                    {
                        if (!installedFontNames.Contains(font))
                        {
                            Console.WriteLine($"Shape ID {shape.ID} on Page ID {page.ID} uses unsupported font: {font}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}