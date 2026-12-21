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
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Example modification: change the text of the first shape on the first page, if any
                if (diagram.Pages.Count > 0 && diagram.Pages[0].Shapes.Count > 0)
                {
                    Aspose.Diagram.Shape firstShape = diagram.Pages[0].Shapes[0];
                    // Clear existing text
                    firstShape.Text.Value.Clear();
                    // Add new text
                    firstShape.Text.Value.Add(new Txt("Modified"));
                }

                // Save the modified diagram to a new file, preserving master definitions
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}