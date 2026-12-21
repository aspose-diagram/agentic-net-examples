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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least three pages (zero‑based index)
                if (diagram.Pages.Count < 3)
                {
                    Console.Error.WriteLine("The diagram does not contain a third page.");
                    return;
                }

                // Get the third page (page index 2)
                Page page = diagram.Pages[2];

                // Iterate over all shapes on the third page
                foreach (Shape shape in page.Shapes)
                {
                    // Set text rotation to 90 degrees (convert to radians)
                    shape.TextXForm.TxtAngle.Value = (Math.PI / 180) * 90;
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}