using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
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
                // Determine the next available page ID
                int maxId = 0;
                foreach (Page existingPage in diagram.Pages)
                {
                    if (existingPage.ID > maxId)
                        maxId = existingPage.ID;
                }

                // Create a new blank page
                Page newPage = new Page();
                newPage.ID = maxId + 1;
                newPage.Name = $"Page-{newPage.ID}";

                // Set page size to A4 dimensions (in inches)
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