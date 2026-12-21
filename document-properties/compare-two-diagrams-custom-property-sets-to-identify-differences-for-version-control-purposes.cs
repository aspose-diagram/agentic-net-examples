using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load both diagrams inside using blocks
            using (Diagram diagram1 = new Diagram(inputPath))
            using (Diagram diagram2 = new Diagram(secondPath))
            {
                // Extract custom properties from each diagram
                var props1 = GetCustomProperties(diagram1);
                var props2 = GetCustomProperties(diagram2);

                // Report added properties (present in second but not in first)
                foreach (var kvp in props2)
                {
                    if (!props1.ContainsKey(kvp.Key))
                    {
                        Console.WriteLine($"Added: {kvp.Key} = {kvp.Value}");
                    }
                }

                // Report removed properties (present in first but not in second)
                foreach (var kvp in props1)
                {
                    if (!props2.ContainsKey(kvp.Key))
                    {
                        Console.WriteLine($"Removed: {kvp.Key} = {kvp.Value}");
                    }
                }

                // Report modified properties (present in both but with different values)
                foreach (var kvp in props1)
                {
                    if (props2.TryGetValue(kvp.Key, out string newValue) && kvp.Value != newValue)
                    {
                        Console.WriteLine($"Modified: {kvp.Key}: {kvp.Value} -> {newValue}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }

    // Extracts custom properties from a diagram into a dictionary (case‑insensitive keys)
    private static Dictionary<string, string> GetCustomProperties(Diagram diagram)
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var customProps = diagram.DocumentProps.CustomProps;
            foreach (CustomProp prop in customProps)
            {
                string value = GetPropValueAsString(prop);
                dict[prop.Name] = value;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error extracting custom properties: {ex.Message}");
        }
        return dict;
    }

    // Converts a CustomProp value to its string representation based on its type
    private static string GetPropValueAsString(CustomProp prop)
    {
        try
        {
            switch (prop.PropType)
            {
                case PropType.String:
                    return prop.CustomValue.ValueString ?? string.Empty;
                case PropType.Bool:
                    return prop.CustomValue.ValueBool.ToString();
                case PropType.Date:
                    return prop.CustomValue.ValueDate.ToString("o");
                case PropType.Number:
                    return prop.CustomValue.ValueNumber.ToString();
                default:
                    return string.Empty;
            }
        }
        catch
        {
            return string.Empty;
        }
    }
}