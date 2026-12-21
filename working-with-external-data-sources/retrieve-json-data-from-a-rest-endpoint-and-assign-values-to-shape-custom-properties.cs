using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // REST endpoint returning JSON data
        string jsonUrl = "https://example.com/data.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Retrieve JSON data from the REST endpoint
        string jsonContent;
        try
        {
            using (HttpClient client = new HttpClient())
            {
                jsonContent = client.GetStringAsync(jsonUrl).Result;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to retrieve JSON data: {ex.Message}");
            return;
        }

        // Parse JSON into a list of dictionaries (each representing a shape's data)
        List<Dictionary<string, string>> shapeDataList;
        try
        {
            shapeDataList = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(jsonContent);
            if (shapeDataList == null)
                shapeDataList = new List<Dictionary<string, string>>();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to parse JSON data: {ex.Message}");
            return;
        }

        // Helper to find data for a given shape ID
        Dictionary<string, string>? FindDataForShape(long shapeId)
        {
            foreach (var dict in shapeDataList)
            {
                if (dict.TryGetValue("Id", out string? idStr) && long.TryParse(idStr, out long id) && id == shapeId)
                {
                    return dict;
                }
            }
            return null;
        }

        // Iterate through pages and shapes, assigning custom properties from JSON
        try
        {
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    var data = FindDataForShape(shape.ID);
                    if (data == null)
                        continue; // No matching JSON entry for this shape

                    // Example: expect JSON fields "PropName" and "PropValue"
                    if (data.TryGetValue("PropName", out string? propName) && data.TryGetValue("PropValue", out string? propValue))
                    {
                        // Check if the property already exists
                        Prop? existingProp = null;
                        foreach (Prop p in shape.Props)
                        {
                            if (p.Name == propName)
                            {
                                existingProp = p;
                                break;
                            }
                        }

                        if (existingProp != null)
                        {
                            // Update existing property value
                            existingProp.Value.Val = propValue;
                        }
                        else
                        {
                            // Create a new custom property
                            Prop newProp = new Prop();
                            newProp.Name = propName;
                            newProp.Label.Value = propName;
                            newProp.Value.Val = propValue;
                            // Set property type to String
                            newProp.Type.Value = TypePropValue.String;
                            shape.Props.Add(newProp);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error while assigning custom properties: {ex.Message}");
            return;
        }

        // Save the modified diagram
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}