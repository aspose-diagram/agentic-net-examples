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
        // Output SVG file path
        string outputPath = "output.svg";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        try
        {
            // Access custom document properties collection
            var customProps = diagram.DocumentProps.CustomProps;

            // Look for an existing property named "ReviewStatus"
            CustomProp reviewProp = null;
            foreach (CustomProp prop in customProps)
            {
                if (prop.Name == "ReviewStatus")
                {
                    reviewProp = prop;
                    break;
                }
            }

            if (reviewProp != null)
            {
                // Update existing property value
                reviewProp.CustomValue.ValueString = "Pending";
            }
            else
            {
                // Create a new custom property
                var newProp = new CustomProp
                {
                    Name = "ReviewStatus",
                    PropType = PropType.String
                };
                newProp.CustomValue.ValueString = "Pending";
                customProps.Add(newProp);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error setting custom property: {ex.Message}");
            return;
        }

        try
        {
            // Export the diagram to SVG format (metadata is preserved by default)
            diagram.Save(outputPath, SaveFileFormat.Svg);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save SVG: {ex.Message}");
        }
    }
}