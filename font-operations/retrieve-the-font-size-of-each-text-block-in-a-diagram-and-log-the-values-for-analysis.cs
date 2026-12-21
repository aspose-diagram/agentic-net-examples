using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram.
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page.
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip shapes that do not contain text.
                        if (shape.Text == null || string.IsNullOrEmpty(shape.Text.Value?.Text))
                            continue;

                        // Iterate through each character run (Char) in the shape.
                        for (int i = 0; i < shape.Chars.Count; i++)
                        {
                            Aspose.Diagram.Char ch = shape.Chars[i];

                            // Retrieve the font size from the character's Size cell.
                            double fontSize = ch.Size.Value;

                            // Log the font size along with shape identification.
                            Console.WriteLine($"Page ID: {page.ID}, Shape ID: {shape.ID}, Char Index: {i}, Font Size: {fontSize}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}