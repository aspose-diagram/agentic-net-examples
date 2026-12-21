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

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Iterate through shapes on the page
            for (int i = 0; i < page.Shapes.Count; i++)
            {
                Shape shape = page.Shapes[i];

                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Check if the shape contains any text
                string shapeText = shape.Text.Value.ToString();
                if (string.IsNullOrWhiteSpace(shapeText))
                    continue;

                // Center the text vertically within the shape
                shape.TextBlock.VerticalAlign.Value = VerticalAlignValue.Middle;

                // Center the text horizontally for each paragraph
                for (int p = 0; p < shape.Paras.Count; p++)
                {
                    shape.Paras[p].HorzAlign.Value = HorzAlignValue.Center;
                }

                // Optionally, stop after processing the first text-containing shape
                // break;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}