using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // External CSV file containing shape name and value pairs
        string csvPath = "data.csv";
        // Output Visio file
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"CSV file does not exist: {csvPath}");
            return;
        }

        // Load CSV data into a dictionary (key: shape NameU, value: data value)
        var shapeData = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            string[] lines = File.ReadAllLines(csvPath);
            int startIndex = 0;
            // Detect header row (simple heuristic)
            if (lines.Length > 0 && lines[0].Contains(","))
            {
                string[] headerParts = lines[0].Split(',');
                if (headerParts.Length >= 2 && !double.TryParse(headerParts[1], out _))
                {
                    startIndex = 1; // skip header
                }
            }

            for (int i = startIndex; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(',');
                if (parts.Length < 2) continue;

                string shapeName = parts[0].Trim();
                string value = parts[1].Trim();

                if (!shapeData.ContainsKey(shapeName))
                {
                    shapeData.Add(shapeName, value);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading CSV file: {ex.Message}");
            return;
        }

        // Open the Visio diagram and apply data graphics
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape is not deleted
                        if (shape.Del == BOOL.True) continue;

                        // Match shape by its universal name
                        if (!string.IsNullOrEmpty(shape.NameU) && shapeData.TryGetValue(shape.NameU, out string dataValue))
                        {
                            // Add a custom property to store the external data value
                            try
                            {
                                Prop prop = new Prop();
                                prop.Name = "DataValue";
                                prop.Label.Value = "Data Value";
                                prop.Value.Val = dataValue;
                                prop.Type.Value = TypePropValue.String;
                                shape.Props.Add(prop);
                            }
                            catch (Exception ex)
                            {
                                Console.Error.WriteLine($"Failed to add property to shape '{shape.NameU}': {ex.Message}");
                            }

                            // Apply a simple data graphic: change fill color based on numeric value
                            try
                            {
                                if (double.TryParse(dataValue, out double numeric))
                                {
                                    // Example rule: value >= 50 -> green, else red
                                    string colorHex = numeric >= 50 ? "#00FF00" : "#FF0000";
                                    shape.Fill.FillForegnd.Value = colorHex;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.Error.WriteLine($"Failed to set fill color for shape '{shape.NameU}': {ex.Message}");
                            }
                        }
                    }
                }

                // Refresh the diagram to apply changes
                diagram.Refresh();

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing Visio diagram: {ex.Message}");
        }
    }
}