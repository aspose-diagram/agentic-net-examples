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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // List to hold extracted field information
            List<ShapeFieldInfo> extractedInfo = new List<ShapeFieldInfo>();

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Process only non-deleted shapes
                    if (shape.Del == BOOL.False)
                    {
                        // Check if the shape contains any fields
                        if (shape.Fields != null && shape.Fields.Count > 0)
                        {
                            ShapeFieldInfo info = new ShapeFieldInfo
                            {
                                ShapeId = shape.ID,
                                ShapeNameU = shape.NameU,
                                FieldValues = new List<string>()
                            };

                            // Iterate through each field in the shape
                            foreach (Field field in shape.Fields)
                            {
                                // Extract the field's displayed value
                                string fieldValue = field.Value?.Val ?? string.Empty;
                                info.FieldValues.Add(fieldValue);
                            }

                            extractedInfo.Add(info);
                        }
                    }
                }
            }

            // Serialize the collected information to JSON
            string json = JsonSerializer.Serialize(extractedInfo, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Helper class to represent shape field data for JSON serialization
    private class ShapeFieldInfo
    {
        public long ShapeId { get; set; }
        public string ShapeNameU { get; set; }
        public List<string> FieldValues { get; set; }
    }
}