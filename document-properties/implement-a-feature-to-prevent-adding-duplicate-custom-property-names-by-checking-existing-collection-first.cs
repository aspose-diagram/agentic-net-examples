using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Define the custom property to add.
            string newPropName = "MyCustomProp";
            string newPropValue = "SampleValue";

            // Check if a custom property with the same name already exists.
            bool exists = false;
            foreach (CustomProp existingProp in diagram.DocumentProps.CustomProps)
            {
                if (string.Equals(existingProp.Name, newPropName, StringComparison.OrdinalIgnoreCase))
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                // Duplicate found – do not add the property.
                Console.WriteLine($"Custom property \"{newPropName}\" already exists. Skipping addition.");
            }
            else
            {
                // Create a new custom property and set its fields.
                CustomProp customProp = new CustomProp();
                customProp.Name = newPropName;
                customProp.PropType = PropType.String;
                customProp.CustomValue.ValueString = newPropValue;

                // Add the new custom property to the document.
                diagram.DocumentProps.CustomProps.Add(customProp);
                Console.WriteLine($"Custom property \"{newPropName}\" added successfully.");
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}