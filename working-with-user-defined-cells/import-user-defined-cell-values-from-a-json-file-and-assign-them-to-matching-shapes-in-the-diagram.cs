using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and JSON data file
        string inputPath = "input.vsdx";
        string jsonPath = "data.json";
        // Output Visio file
        string outputPath = "output.vsdx";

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

        // Load JSON mapping into a dictionary: shape name -> cell name/value dictionary
        Dictionary<string, Dictionary<string, string>> shapeCellMap = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            using JsonDocument doc = JsonDocument.Parse(jsonContent);
            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement element in doc.RootElement.EnumerateArray())
                {
                    if (element.TryGetProperty("ShapeName", out JsonElement shapeNameElem) &&
                        element.TryGetProperty("Cells", out JsonElement cellsElem) &&
                        shapeNameElem.ValueKind == JsonValueKind.String &&
                        cellsElem.ValueKind == JsonValueKind.Object)
                    {
                        string shapeName = shapeNameElem.GetString() ?? string.Empty;
                        var cellDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (JsonProperty cellProp in cellsElem.EnumerateObject())
                        {
                            cellDict[cellProp.Name] = cellProp.Value.GetString() ?? string.Empty;
                        }
                        shapeCellMap[shapeName] = cellDict;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to read or parse JSON file: {ex.Message}");
            return;
        }

        // Load the Visio diagram and apply user-defined cell values
        try
        {
            using Diagram diagram = new Diagram(inputPath);

            // Iterate all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Match shape by its NameU property
                    if (shape.NameU != null && shapeCellMap.TryGetValue(shape.NameU, out var cellsToSet))
                    {
                        // Apply each user-defined cell value
                        foreach (var kvp in cellsToSet)
                        {
                            string cellName = kvp.Key;
                            string cellValue = kvp.Value;

                            // Try to find existing user-defined cell
                            User? existingUser = null;
                            foreach (User user in shape.Users)
                            {
                                if (string.Equals(user.NameU, cellName, StringComparison.OrdinalIgnoreCase))
                                {
                                    existingUser = user;
                                    break;
                                }
                            }

                            if (existingUser != null)
                            {
                                // Update existing cell value
                                existingUser.Value.Val = cellValue;
                            }
                            else
                            {
                                // Create a new user-defined cell
                                User newUser = new User();
                                newUser.NameU = cellName;
                                newUser.Value.Val = cellValue;
                                shape.Users.Add(newUser);
                            }
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}