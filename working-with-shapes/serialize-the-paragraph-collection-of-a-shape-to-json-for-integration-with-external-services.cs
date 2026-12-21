using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    // DTO to hold paragraph information for JSON serialization
    class ParagraphInfo
    {
        public int Index { get; set; }
        public string HorzAlign { get; set; }
        public double SpLine { get; set; }
    }

    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output JSON file
        string outputPath = "output.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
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
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.False)
                    {
                        targetShape = shape;
                        break;
                    }
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No active shape found on the first page.");
                    return;
                }

                // Collect paragraph information
                List<ParagraphInfo> paragraphs = new List<ParagraphInfo>();
                for (int i = 0; i < targetShape.Paras.Count; i++)
                {
                    var para = targetShape.Paras[i];
                    var info = new ParagraphInfo
                    {
                        Index = i,
                        HorzAlign = para.HorzAlign.Value.ToString(),
                        SpLine = para.SpLine.Value
                    };
                    paragraphs.Add(info);
                }

                // Serialize the paragraph collection to JSON
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(paragraphs, jsonOptions);

                // Write JSON to the output file
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Paragraph collection serialized to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}