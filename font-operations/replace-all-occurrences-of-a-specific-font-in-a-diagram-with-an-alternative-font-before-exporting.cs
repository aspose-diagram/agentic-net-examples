using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Font names to replace
        string sourceFontName = "OldFont";
        string targetFontName = "NewFont";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate over all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Iterate over all character runs in the shape
                        for (int i = 0; i < shape.Chars.Count; i++)
                        {
                            // Check if the character run uses the source font
                            if (shape.Chars[i].FontName != null && shape.Chars[i].FontName.Value == sourceFontName)
                            {
                                // Replace with the target font
                                shape.Chars[i].FontName.Value = targetFontName;
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}