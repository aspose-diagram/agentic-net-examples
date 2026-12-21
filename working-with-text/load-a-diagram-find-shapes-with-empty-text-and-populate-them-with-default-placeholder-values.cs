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
            // Load the Visio diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram.
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the current page.
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve the plain text of the shape.
                    string shapeText = shape.Text?.Value?.Text ?? string.Empty;

                    // Check if the shape's text is empty or whitespace.
                    if (string.IsNullOrWhiteSpace(shapeText))
                    {
                        // Clear any existing text fragments.
                        shape.Text.Value.Clear();

                        // Add the default placeholder text.
                        shape.Text.Value.Add(new Txt("Placeholder"));
                    }
                }
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}