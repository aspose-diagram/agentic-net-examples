using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    // Simple DTO to hold shape dimension data
    public class ShapeInfo
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }

    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path
        string jsonPath = "output.json";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // List to collect shape dimension information
        List<ShapeInfo> shapeInfos = new List<ShapeInfo>();

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve width and height from the shape's XForm
                    double width = shape.XForm.Width.Value;
                    double height = shape.XForm.Height.Value;

                    // Create a ShapeInfo object and add it to the list
                    ShapeInfo info = new ShapeInfo
                    {
                        Id = shape.ID,
                        Name = shape.Name,
                        Width = width,
                        Height = height
                    };
                    shapeInfos.Add(info);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose.Diagram errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        try
        {
            // Serialize the shape information to JSON with indentation
            string json = JsonSerializer.Serialize(shapeInfos, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON content to the output file
            File.WriteAllText(jsonPath, json);
        }
        catch (Exception ex)
        {
            // Write any file I/O errors to the error stream
            Console.Error.WriteLine($"Error writing JSON file: {ex.Message}");
        }
    }
}