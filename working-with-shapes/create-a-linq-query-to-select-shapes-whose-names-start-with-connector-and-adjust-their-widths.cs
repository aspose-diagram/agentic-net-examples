using System;
using System.IO;
using System.Linq;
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
            // Load the Visio diagram from the input file inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // LINQ query to select shapes whose names start with "Connector".
                    var connectorShapes = page.Shapes
                        .Cast<Shape>()
                        .Where(s => !string.IsNullOrEmpty(s.Name) && s.Name.StartsWith("Connector"))
                        .ToList();

                    // Adjust the width of each selected shape.
                    foreach (Shape shape in connectorShapes)
                    {
                        // Set the width to a desired value (e.g., 2.0 inches).
                        shape.XForm.Width.Value = 2.0;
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