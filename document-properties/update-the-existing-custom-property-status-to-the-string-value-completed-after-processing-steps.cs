using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Access custom document properties collection
            var customProps = diagram.DocumentProps.CustomProps;

            // Find the custom property named "Status"
            for (int i = 0; i < customProps.Count; i++)
            {
                var prop = customProps[i];
                if (prop.Name == "Status")
                {
                    // Ensure the property type is string
                    prop.PropType = PropType.String;

                    // Update the property's value to "Completed"
                    prop.CustomValue.ValueString = "Completed";
                    break;
                }
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}