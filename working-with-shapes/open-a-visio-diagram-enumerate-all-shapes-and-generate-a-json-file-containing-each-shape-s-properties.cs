using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output JSON file
        string outputPath = "shapes.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collection to hold shape information
                List<ShapeInfo> shapeInfos = new List<ShapeInfo>();

                // Manual page index counter (Page does not expose an index property)
                int pageIndex = 0;

                // Iterate through each page
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes marked as deleted
                        if (shape.Del == BOOL.True)
                        {
                            continue;
                        }

                        // Gather basic properties of the shape
                        ShapeInfo info = new ShapeInfo
                        {
                            PageIndex = pageIndex,
                            ShapeId = shape.ID,
                            NameU = shape.NameU,
                            Type = (int)shape.Type,
                            Text = shape.Text != null ? shape.Text.Value.Text : string.Empty,
                            PinX = shape.XForm != null ? shape.XForm.PinX.Value : 0,
                            PinY = shape.XForm != null ? shape.XForm.PinY.Value : 0,
                            Width = shape.XForm != null ? shape.XForm.Width.Value : 0,
                            Height = shape.XForm != null ? shape.XForm.Height.Value : 0
                        };

                        shapeInfos.Add(info);
                    }

                    pageIndex++;
                }

                // Serialize the shape information to JSON
                JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(shapeInfos, jsonOptions);
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Shape information saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // DTO for JSON serialization
    public class ShapeInfo
    {
        public int PageIndex { get; set; }
        public long ShapeId { get; set; }
        public string NameU { get; set; }
        public int Type { get; set; }
        public string Text { get; set; }
        public double PinX { get; set; }
        public double PinY { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}