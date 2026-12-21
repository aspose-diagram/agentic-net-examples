using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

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

            // Define mapping from external field names to shape property names
            var fieldMap = new Dictionary<string, string>
            {
                { "ExternalName1", "PropName1" },
                { "ExternalName2", "PropName2" }
            };

            // Simulated external data values for the external field names
            var externalData = new Dictionary<string, string>
            {
                { "ExternalName1", "Value1" },
                { "ExternalName2", "Value2" }
            };

            // Iterate through all pages and shapes to apply the mapping
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    foreach (var mapping in fieldMap)
                    {
                        string externalName = mapping.Key;
                        string propName = mapping.Value;

                        // Retrieve the value from the simulated external data source
                        if (!externalData.TryGetValue(externalName, out string externalValue))
                            continue; // No value to assign

                        // Search for an existing custom property with the target name
                        Prop existingProp = null;
                        foreach (Prop prop in shape.Props)
                        {
                            if (prop.Name == propName)
                            {
                                existingProp = prop;
                                break;
                            }
                        }

                        if (existingProp != null)
                        {
                            // Update the existing property's value
                            existingProp.Value.Val = externalValue;
                        }
                        else
                        {
                            // Create a new custom property and add it to the shape
                            Prop newProp = new Prop();
                            newProp.Name = propName;
                            newProp.Label.Value = propName; // Use the property name as label
                            newProp.Value.Val = externalValue;
                            newProp.Type.Value = TypePropValue.String;
                            shape.Props.Add(newProp);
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