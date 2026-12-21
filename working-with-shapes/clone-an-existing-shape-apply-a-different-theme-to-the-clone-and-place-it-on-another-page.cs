using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page and one shape to work with
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                Page sourcePage = diagram.Pages[0];
                if (sourcePage.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The source page contains no shapes.");
                    return;
                }

                // Retrieve the first shape on the source page
                Shape sourceShape = sourcePage.Shapes[0];

                // Create a new Shape instance and copy the source shape's data into it
                Shape clonedShape = new Shape();
                clonedShape.Copy(sourceShape);

                // Apply a different preset theme to the cloned shape
                clonedShape.PresetTheme = PresetThemeValue.Bubble;
                clonedShape.PresetThemeVariant = PresetThemeVariantValue.Variant2;

                // Determine the target page (second page if it exists, otherwise create a new one)
                Page targetPage;
                if (diagram.Pages.Count > 1)
                {
                    targetPage = diagram.Pages[1];
                }
                else
                {
                    // Create a new page and add it to the diagram
                    targetPage = new Page();
                    diagram.Pages.Add(targetPage);
                }

                // Add the cloned shape to the target page
                targetPage.Shapes.Add(clonedShape);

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