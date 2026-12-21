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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the custom properties collection
                CustomPropCollection customProps = diagram.DocumentProps.CustomProps;

                // Collect properties with null or empty values for removal
                var propsToRemove = new System.Collections.Generic.List<CustomProp>();

                for (int i = 0; i < customProps.Count; i++)
                {
                    CustomProp prop = customProps[i];

                    // Determine if the property's value is considered null/empty
                    bool isNullOrEmpty = false;

                    switch (prop.PropType)
                    {
                        case PropType.String:
                            // For string type, check ValueString
                            if (string.IsNullOrEmpty(prop.CustomValue?.ValueString))
                                isNullOrEmpty = true;
                            break;
                        case PropType.Number:
                            // Number type cannot be null; skip
                            break;
                        case PropType.Date:
                            // Date type cannot be null; skip
                            break;
                        case PropType.Bool:
                            // Bool type cannot be null; skip
                            break;
                        default:
                            // Unknown type; treat as not removable
                            break;
                    }

                    if (isNullOrEmpty)
                    {
                        propsToRemove.Add(prop);
                    }
                }

                // Remove the identified custom properties
                foreach (CustomProp prop in propsToRemove)
                {
                    customProps.Remove(prop);
                }

                // Save the cleaned diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}