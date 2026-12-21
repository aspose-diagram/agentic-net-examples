using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file and output CSV file paths.
        string inputPath = "input.vsdx";
        string outputPath = "fonts.csv";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Collect unique font names used in the diagram.
            HashSet<string> uniqueFonts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Font font in diagram.Fonts)
            {
                // Add the font name to the set.
                if (!string.IsNullOrEmpty(font.Name))
                {
                    uniqueFonts.Add(font.Name);
                }
            }

            // Write the unique font names to a CSV file (one name per line).
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                foreach (string fontName in uniqueFonts)
                {
                    writer.WriteLine(fontName);
                }
            }

            Console.WriteLine($"Extracted {uniqueFonts.Count} unique font(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}