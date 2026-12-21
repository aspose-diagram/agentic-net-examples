using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output JSON file path
        string outputPath = "output.json";

        // List to hold shape ID and hyperlink URL pairs
        List<ShapeLinkInfo> links = new List<ShapeLinkInfo>();

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape has a Hyperlinks collection
                    if (shape.Hyperlinks != null)
                    {
                        // Iterate through each hyperlink of the shape
                        foreach (Hyperlink link in shape.Hyperlinks)
                        {
                            // Retrieve the URL address; fallback to empty string if null
                            string url = link.Address != null ? link.Address.Value : string.Empty;

                            // Add the shape ID and URL to the list
                            links.Add(new ShapeLinkInfo
                            {
                                Id = shape.ID,
                                Url = url
                            });
                        }
                    }
                }
            }

            // Serialize the list to JSON with indentation
            string json = JsonSerializer.Serialize(links, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }
    }

    // Simple DTO for JSON serialization
    private class ShapeLinkInfo
    {
        public long Id { get; set; }
        public string Url { get; set; }
    }
}