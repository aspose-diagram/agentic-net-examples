using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing masters to validate
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Define company style guidelines
            string requiredLineColor = "#FF0000"; // Example required line color (red)
            HashSet<string> allowedFonts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Arial",
                "Calibri"
                // Add other permitted font names here
            };

            // Iterate through each master shape in the diagram
            foreach (Master master in diagram.Masters)
            {
                // Iterate through each shape that belongs to the master
                foreach (Shape shape in master.Shapes)
                {
                    // Validate line color
                    string lineColor = shape.Line.LineColor.Value;
                    if (!string.Equals(lineColor, requiredLineColor, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"[Line Color Mismatch] Master '{master.Name}', Shape ID {shape.ID}: Line color '{lineColor}' does not match required '{requiredLineColor}'.");
                    }

                    // Validate font settings for each character run in the shape
                    for (int i = 0; i < shape.Chars.Count; i++)
                    {
                        string fontName = shape.Chars[i].FontName.Value;
                        if (!allowedFonts.Contains(fontName))
                        {
                            Console.WriteLine($"[Font Mismatch] Master '{master.Name}', Shape ID {shape.ID}, Char index {i}: Font '{fontName}' is not allowed.");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}