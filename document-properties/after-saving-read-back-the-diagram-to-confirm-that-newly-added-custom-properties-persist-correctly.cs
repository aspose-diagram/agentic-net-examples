using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram, add a custom property, and save it
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new custom property
                CustomProp customProp = new CustomProp();
                customProp.Name = "MyCustomProp";
                customProp.PropType = PropType.String;
                customProp.CustomValue.ValueString = "Hello World";

                // Add the custom property to the document properties collection
                diagram.DocumentProps.CustomProps.Add(customProp);

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram modification or saving: {ex.Message}");
            return;
        }

        // Verify that the custom property persisted after reloading the diagram
        try
        {
            using (Diagram loadedDiagram = new Diagram(outputPath))
            {
                bool found = false;
                // Iterate through custom properties to locate the one we added
                for (int i = 0; i < loadedDiagram.DocumentProps.CustomProps.Count; i++)
                {
                    CustomProp prop = loadedDiagram.DocumentProps.CustomProps[i];
                    if (prop.Name == "MyCustomProp")
                    {
                        found = true;
                        string value = prop.CustomValue.ValueString;
                        if (value == "Hello World")
                        {
                            Console.WriteLine("Custom property persisted correctly.");
                        }
                        else
                        {
                            Console.Error.WriteLine($"Custom property value mismatch. Expected 'Hello World', found '{value}'.");
                        }
                        break;
                    }
                }

                if (!found)
                {
                    Console.Error.WriteLine("Custom property was not found after reloading the diagram.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram reload or verification: {ex.Message}");
        }
    }
}