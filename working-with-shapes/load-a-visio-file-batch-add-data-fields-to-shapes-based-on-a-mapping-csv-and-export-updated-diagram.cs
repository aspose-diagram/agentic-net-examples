using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file, CSV mapping file, and output Visio file paths
        string inputPath = "input.vsdx";
        string csvPath = "mapping.csv";
        string outputPath = "output.vsdx";

        // Verify that the input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify that the CSV mapping file exists
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"CSV file does not exist: {csvPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read all lines from the CSV mapping file
                string[] lines = File.ReadAllLines(csvPath);
                foreach (string line in lines)
                {
                    // Skip empty or whitespace-only lines
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Expected CSV format: ShapeName,FieldName,FieldValue
                    string[] parts = line.Split(',');
                    if (parts.Length < 3)
                        continue; // Invalid line, skip

                    string shapeName = parts[0].Trim();
                    string fieldName = parts[1].Trim();
                    string fieldValue = parts[2].Trim();

                    // Iterate through all pages and shapes to find the matching shape
                    foreach (Page page in diagram.Pages)
                    {
                        foreach (Shape shape in page.Shapes)
                        {
                            // Match shape by its universal name
                            if (shape.NameU == shapeName)
                            {
                                // Create a new custom property (Prop) for the shape
                                Prop prop = new Prop();
                                prop.Name = fieldName;                     // Property internal name
                                prop.Label.Value = fieldName;               // Display label (use .Value, not direct assignment)
                                prop.Value.Val = fieldValue;                // Property value
                                // Set the property type to string
                                prop.Type.Value = TypePropValue.String;

                                // Add the property to the shape's custom properties collection
                                shape.Props.Add(prop);
                            }
                        }
                    }
                }

                // Save the updated diagram to the output file in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}