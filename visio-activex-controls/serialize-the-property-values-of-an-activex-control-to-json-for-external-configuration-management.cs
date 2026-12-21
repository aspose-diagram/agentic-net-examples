using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // List to hold serialized control data
            List<Dictionary<string, object>> controlsData = new List<Dictionary<string, object>>();

            // Iterate through all pages and shapes to find ActiveX controls
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check if the shape contains an ActiveX control
                    if (shape.ActiveXControl != null)
                    {
                        var control = shape.ActiveXControl;
                        var controlInfo = new Dictionary<string, object>();

                        // Store the control type
                        controlInfo["ControlType"] = control.Type.ToString();

                        // Use reflection to read all readable properties of the specific control
                        PropertyInfo[] properties = control.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        foreach (PropertyInfo prop in properties)
                        {
                            // Skip the Type property (already captured) and indexers
                            if (!prop.CanRead || prop.GetIndexParameters().Length > 0)
                                continue;

                            try
                            {
                                object value = prop.GetValue(control);
                                if (value is byte[] bytes)
                                {
                                    // Convert binary data to Base64 string for JSON
                                    controlInfo[prop.Name] = Convert.ToBase64String(bytes);
                                }
                                else
                                {
                                    controlInfo[prop.Name] = value;
                                }
                            }
                            catch
                            {
                                // Ignore any property that throws during get
                            }
                        }

                        controlsData.Add(controlInfo);
                    }
                }
            }

            // Serialize the collected control data to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(controlsData, jsonOptions);

            // Write JSON to output file
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}