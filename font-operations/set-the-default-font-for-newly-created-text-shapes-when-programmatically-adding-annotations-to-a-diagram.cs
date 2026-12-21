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
            // Set the global default font before loading the diagram
            FontConfigs.DefaultFontName = "Arial";

            // Load the existing diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Use the first page for adding the annotation
                Page page = diagram.Pages[0];

                // Add a text shape (annotation) to the page
                // Parameters: pinX, pinY, width, height, text
                Shape annotationShape = page.AddText(5.0, 5.0, 2.0, 1.0, "This is an annotation with the default font.");

                // Optional: enforce the default font on all character runs
                for (int i = 0; i < annotationShape.Chars.Count; i++)
                {
                    annotationShape.Chars[i].FontName.Value = "Arial";
                }

                // Save the modified diagram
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