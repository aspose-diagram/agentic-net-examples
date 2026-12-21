using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Dictionary to hold shape ID -> list of font names
            Dictionary<long, List<string>> shapeFontMap = new Dictionary<long, List<string>>();

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Use a HashSet to avoid duplicate font names per shape
                    HashSet<string> fonts = new HashSet<string>();

                    // Iterate through all character runs in the shape
                    for (int i = 0; i < shape.Chars.Count; i++)
                    {
                        // Font index for the character run
                        int fontId = shape.Chars[i].Font.Value;

                        try
                        {
                            // Attempt to resolve the font name from the diagram's font table
                            string fontName = diagram.Fonts[fontId].Name;
                            fonts.Add(fontName);
                        }
                        catch
                        {
                            // Fallback: use the numeric font ID as a string if resolution fails
                            fonts.Add(fontId.ToString());
                        }
                    }

                    // Store the collected font names for the current shape
                    shapeFontMap[shape.ID] = new List<string>(fonts);
                }
            }

            // Output the results
            Console.WriteLine("Extracted font names per shape:");
            foreach (var kvp in shapeFontMap)
            {
                Console.WriteLine($"Shape ID {kvp.Key}: {string.Join(", ", kvp.Value)}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}