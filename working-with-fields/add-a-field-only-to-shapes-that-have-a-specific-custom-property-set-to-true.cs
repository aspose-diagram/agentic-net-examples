using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Name of the custom property that controls field addition
                const string targetPropName = "AddField";

                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Determine whether the shape has the target custom property set to "True"
                        bool addField = false;
                        foreach (Prop prop in shape.Props)
                        {
                            if (prop.Name == targetPropName && prop.Value != null && prop.Value.Val == "True")
                            {
                                addField = true;
                                break;
                            }
                        }

                        // If the condition is met, add a new static text field to the shape
                        if (addField)
                        {
                            // Create a new field instance
                            Field field = new Field();

                            // Set the field's static text value
                            field.Value.Val = "Added";

                            // Use the Undefined type for the field (safe default)
                            field.Type.Value = TypeFieldValue.Undefined;

                            // Add the field to the shape's field collection
                            shape.Fields.Add(field);
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}