using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // Output plain‑text file that will contain the extracted shape texts
        string outputPath = "output.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Collect text from all shapes in the diagram
            StringBuilder sb = new StringBuilder();

            // Iterate through each page
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve the plain text of the shape's text block
                    string shapeText = shape.Text.Value.ToString();

                    // If the shape contains any text, append it to the output
                    if (!string.IsNullOrWhiteSpace(shapeText))
                    {
                        // Include shape ID for reference (optional)
                        sb.AppendLine($"Shape ID {shape.ID}:");
                        sb.AppendLine(shapeText);
                        sb.AppendLine(); // Blank line between shapes
                    }
                }
            }

            // Write the collected text to the output file
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"Text content exported successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}