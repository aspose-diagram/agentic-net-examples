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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a custom stylesheet that will be used for text alignment
                StyleSheet style = new StyleSheet();
                style.ID = diagram.StyleSheets.Count + 1;
                style.Name = "CenterAlignment";

                // Add the stylesheet to the document
                diagram.StyleSheets.Add(style);

                // Ensure the diagram has at least two pages
                if (diagram.Pages.Count < 2)
                {
                    Console.Error.WriteLine("The diagram does not contain a second page.");
                    return;
                }

                // Get the second page (index 1)
                Page page = diagram.Pages[1];

                // Apply the custom stylesheet to the page
                page.ApplyStyle(style.ID, style.ID, style.ID);

                // Align all paragraph texts to center on this page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Iterate through each paragraph in the shape
                    for (int i = 0; i < shape.Paras.Count; i++)
                    {
                        // Set horizontal alignment to center
                        shape.Paras[i].HorzAlign.Value = HorzAlignValue.Center;
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}