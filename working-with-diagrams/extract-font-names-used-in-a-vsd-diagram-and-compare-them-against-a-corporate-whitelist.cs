using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path (VSD format)
        string inputPath = "input.vsd";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Corporate whitelist of allowed font names
        string[] whitelist = new string[]
        {
            "Arial",
            "Calibri",
            "Times New Roman"
        };
        HashSet<string> whitelistSet = new HashSet<string>(whitelist, StringComparer.OrdinalIgnoreCase);

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect all font names used in the diagram
                HashSet<string> usedFonts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (Font font in diagram.Fonts)
                {
                    if (!string.IsNullOrEmpty(font.Name))
                    {
                        usedFonts.Add(font.Name);
                    }
                }

                // Report each used font and its compliance status
                Console.WriteLine("Font usage report:");
                foreach (string fontName in usedFonts)
                {
                    bool isWhitelisted = whitelistSet.Contains(fontName);
                    string status = isWhitelisted ? "Allowed (whitelisted)" : "Not allowed (outside whitelist)";
                    Console.WriteLine($"- {fontName}: {status}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}