using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over all custom document properties
                foreach (CustomProp prop in diagram.DocumentProps.CustomProps)
                {
                    string value = string.Empty;

                    // Determine the property type and extract its value accordingly
                    switch (prop.PropType)
                    {
                        case PropType.String:
                            value = prop.CustomValue.ValueString;
                            break;
                        case PropType.Bool:
                            // BOOL values should be compared using standard bool logic
                            value = prop.CustomValue.ValueBool ? "True" : "False";
                            break;
                        case PropType.Date:
                            value = prop.CustomValue.ValueDate.ToString();
                            break;
                        case PropType.Number:
                            value = prop.CustomValue.ValueNumber.ToString();
                            break;
                        default:
                            value = string.Empty;
                            break;
                    }

                    // Output the name‑value pair to the console
                    Console.WriteLine($"{prop.Name}: {value}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
