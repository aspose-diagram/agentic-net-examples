using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Iterate over each shape on the current page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Create a new custom property to hold the timestamp.
                        Prop timestampProp = new Prop();
                        timestampProp.Name = "Timestamp";
                        // Assign the timestamp value using the .Val accessor.
                        timestampProp.Value.Val = DateTime.Now.ToString("o");
                        // Optionally set a label for the property.
                        timestampProp.Label.Value = "Timestamp";

                        // Add the timestamp property to the shape's property collection.
                        shape.Props.Add(timestampProp);
                    }
                }

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}