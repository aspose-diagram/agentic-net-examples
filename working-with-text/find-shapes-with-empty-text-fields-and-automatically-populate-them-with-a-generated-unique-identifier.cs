using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve the plain text of the shape
                    string text = shape.Text.Value.Text;

                    // Check for empty or whitespace-only text
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        // Generate a unique identifier
                        string uniqueId = Guid.NewGuid().ToString();

                        // Clear any existing text fragments
                        shape.Text.Value.Clear();

                        // Add the unique identifier as the shape's text
                        shape.Text.Value.Add(new Txt(uniqueId));
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Processed diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}