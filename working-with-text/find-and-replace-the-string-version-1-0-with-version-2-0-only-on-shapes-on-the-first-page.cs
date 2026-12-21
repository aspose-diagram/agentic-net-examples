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

            // Get the first page
            Page firstPage = diagram.Pages[0];

            // Iterate over all shapes on the first page
            foreach (Shape shape in firstPage.Shapes)
            {
                // Iterate over each text run within the shape
                foreach (FormatTxt fmt in shape.Text.Value)
                {
                    // Cast to Txt to access the actual text string
                    if (fmt is Txt txt && txt.Text != null && txt.Text.Contains("Version 1.0"))
                    {
                        // Replace the target substring
                        txt.Text = txt.Text.Replace("Version 1.0", "Version 2.0");
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}