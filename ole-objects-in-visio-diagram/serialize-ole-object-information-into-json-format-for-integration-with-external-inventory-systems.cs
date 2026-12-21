using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing OLE objects
        string inputPath = "input.vsdx";
        // Output JSON file with serialized OLE information
        string outputPath = "output.json";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // List to hold extracted OLE object information
            List<OleInfo> oleInfos = new List<OleInfo>();

            // Iterate through all pages
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Check if the shape is a foreign OLE object
                    if (shape.Type == TypeValue.Foreign &&
                        shape.ForeignData != null &&
                        shape.ForeignData.ForeignType == ForeignType.Object &&
                        shape.ForeignData.ObjectData != null &&
                        shape.ForeignData.ObjectData.Length > 0)
                    {
                        // Extract basic properties
                        long shapeId = shape.ID;
                        string objectSource = shape.ForeignData.ObjectSourceFullName ?? string.Empty;
                        string objectType = shape.ForeignData.ObjectType.ToString();
                        string foreignType = shape.ForeignData.ForeignType.ToString();

                        // Extract dimensions from the shape's XForm cells
                        double? width = null;
                        double? height = null;
                        try
                        {
                            width = Convert.ToDouble(shape.XForm.Width.Value);
                            height = Convert.ToDouble(shape.XForm.Height.Value);
                        }
                        catch
                        {
                            // If conversion fails, leave dimensions as null
                        }

                        // Create DTO for JSON serialization
                        OleInfo info = new OleInfo
                        {
                            ShapeId = shapeId,
                            ObjectSourceFullName = objectSource,
                            ObjectType = objectType,
                            ForeignType = foreignType,
                            Width = width,
                            Height = height
                        };

                        oleInfos.Add(info);
                    }
                }
            }

            // Serialize the list to JSON with indentation for readability
            string json = JsonSerializer.Serialize(oleInfos, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // DTO class representing OLE object details
    private class OleInfo
    {
        public long ShapeId { get; set; }
        public string ObjectSourceFullName { get; set; }
        public string ObjectType { get; set; }
        public string ForeignType { get; set; }
        public double? Width { get; set; }
        public double? Height { get; set; }
    }
}