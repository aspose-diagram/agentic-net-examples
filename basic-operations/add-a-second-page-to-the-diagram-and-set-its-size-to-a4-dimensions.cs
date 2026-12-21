using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file after adding a page
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new page
                Page newPage = new Page();

                // Set a name for the new page (optional)
                newPage.Name = "Page2";

                // Set page size to A4 dimensions (8.27 x 11.69 inches)
                newPage.PageSheet.PageProps.PageWidth.Value = 8.27;
                newPage.PageSheet.PageProps.PageHeight.Value = 11.69;

                // Add the new page to the diagram
                diagram.Pages.Add(newPage);

                // Save the modified diagram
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