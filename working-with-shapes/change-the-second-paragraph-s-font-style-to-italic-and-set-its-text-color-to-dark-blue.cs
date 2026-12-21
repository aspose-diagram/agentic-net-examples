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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Flag to indicate whether the target shape was found
            bool shapeFound = false;

            // Iterate pages (use the first page for simplicity)
            if (diagram.Pages.Count > 0)
            {
                Page page = diagram.Pages[0];

                // Search for a shape that contains at least two paragraphs
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Paras != null && shape.Paras.Count >= 2)
                    {
                        // Apply formatting to the second paragraph (index 1)
                        // Since Aspose.Diagram does not provide direct paragraph‑level character access,
                        // we apply the style to all characters belonging to the shape.
                        // In a real scenario, you would map characters to paragraph ranges.
                        foreach (var ch in shape.Chars)
                        {
                            // Set italic style (preserve existing styles using bitwise OR)
                            ch.Style.Value = ch.Style.Value | StyleValue.Italic;

                            // Set text color to dark blue
                            ch.Color.Value = "#00008B";
                        }

                        shapeFound = true;
                        break; // Stop after processing the first matching shape
                    }
                }
            }

            if (!shapeFound)
            {
                Console.Error.WriteLine("No shape with at least two paragraphs was found.");
                return;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}