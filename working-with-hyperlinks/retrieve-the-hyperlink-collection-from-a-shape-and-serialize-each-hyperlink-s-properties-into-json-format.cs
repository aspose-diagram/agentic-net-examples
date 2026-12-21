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
        // Output JSON file path
        string outputPath = "output.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // List to hold hyperlink information for all shapes
                List<HyperlinkInfo> hyperlinkInfos = new List<HyperlinkInfo>();

                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape has a hyperlink collection
                        if (shape.Hyperlinks != null)
                        {
                            // Iterate through each hyperlink attached to the shape
                            foreach (Hyperlink link in shape.Hyperlinks)
                            {
                                // Build a serializable object with the required hyperlink properties
                                HyperlinkInfo info = new HyperlinkInfo
                                {
                                    ShapeId = shape.ID,
                                    ShapeName = shape.Name,
                                    HyperlinkName = link.Name,
                                    Address = link.Address?.Value,
                                    SubAddress = link.SubAddress?.Value,
                                    Description = link.Description?.Value,
                                    // BoolValue must be accessed via .Value and compared to BOOL enum
                                    NewWindow = link.NewWindow != null && link.NewWindow.Value == BOOL.True
                                };

                                hyperlinkInfos.Add(info);
                            }
                        }
                    }
                }

                // Serialize the collected hyperlink information to JSON with indentation
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(hyperlinkInfos, jsonOptions);

                // Write the JSON output to the specified file
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Hyperlink data has been written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // DTO class used for JSON serialization of hyperlink data
    private class HyperlinkInfo
    {
        public long ShapeId { get; set; }
        public string ShapeName { get; set; }
        public string HyperlinkName { get; set; }
        public string Address { get; set; }
        public string SubAddress { get; set; }
        public string Description { get; set; }
        public bool NewWindow { get; set; }
    }
}