using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Retrieve custom document properties whose names start with "Dept"
            var deptProperties = diagram.DocumentProps.CustomProps
                .Where(p => p.Name != null && p.Name.StartsWith("Dept", StringComparison.OrdinalIgnoreCase));

            // List the name and value of each matching property
            foreach (var prop in deptProperties)
            {
                string value = GetCustomPropValueAsString(prop);
                Console.WriteLine($"{prop.Name}: {value}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper method to extract the string representation of a CustomProp value
    private static string GetCustomPropValueAsString(CustomProp prop)
    {
        if (prop == null) return string.Empty;

        // Determine the value based on the property type
        switch (prop.PropType)
        {
            case PropType.String:
                return prop.CustomValue.ValueString ?? string.Empty;
            case PropType.Bool:
                return prop.CustomValue.ValueBool ? "True" : "False";
            case PropType.Date:
                return prop.CustomValue.ValueDate.ToString("o");
            case PropType.Number:
                return prop.CustomValue.ValueNumber.ToString();
            default:
                return string.Empty;
        }
    }
}