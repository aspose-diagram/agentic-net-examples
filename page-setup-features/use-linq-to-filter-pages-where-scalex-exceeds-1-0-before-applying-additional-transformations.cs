using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Use LINQ to select pages where the horizontal scaling factor (ScaleX) exceeds 1.0.
            var pagesToTransform = diagram.Pages
                .Cast<Page>()
                .Where(p => p.PageSheet.PrintProps.ScaleX.Value > 1.0)
                .ToList();

            // Apply additional transformations to the filtered pages.
            foreach (Page page in pagesToTransform)
            {
                // Example transformation: reset both ScaleX and ScaleY to 1.0.
                page.PageSheet.PrintProps.ScaleX.Value = 1.0;
                page.PageSheet.PrintProps.ScaleY.Value = 1.0;
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}