using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Create a new custom property
                        Prop customProp = new Prop();
                        customProp.Name = "MyCustomProp";
                        // Set the value of the property
                        customProp.Value.Val = "CustomValue";
                        // Set a label for the property (optional)
                        customProp.Label.Value = "Custom Property";
                        // Define the property type as string
                        customProp.Type.Value = TypePropValue.String;

                        // Add the custom property to the shape
                        shape.Props.Add(customProp);
                    }
                }

                // Export the diagram to CSV; custom shape properties become additional columns
                diagram.Save(outputPath, SaveFileFormat.Csv);
            }

            Console.WriteLine($"Diagram exported to CSV successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}