using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // JSON file containing placeholder replacements
        string jsonPath = "data.json";
        // Output PDF file path
        string outputPdfPath = "output.pdf";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"JSON file does not exist: {jsonPath}");
            return;
        }

        // Load replacement dictionary from JSON
        Dictionary<string, string> replacements;
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            replacements = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonContent);
            if (replacements == null)
            {
                Console.Error.WriteLine("Failed to parse JSON replacements.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading JSON file: {ex.Message}");
            return;
        }

        // Load the Visio diagram and perform replacements
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Perform placeholder replacements for the current shape
                        foreach (KeyValuePair<string, string> kvp in replacements)
                        {
                            // Replace placeholder text with the corresponding value
                            // shape.ReplaceText replaces all occurrences within the shape
                            shape.ReplaceText(kvp.Key, kvp.Value);
                        }
                    }
                }

                // Export the modified diagram to PDF
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        Console.WriteLine($"Diagram exported successfully to {outputPdfPath}");
    }
}