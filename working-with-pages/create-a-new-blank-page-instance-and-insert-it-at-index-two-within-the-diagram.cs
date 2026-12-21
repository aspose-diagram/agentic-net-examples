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
            // Load the existing diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Determine the maximum existing page ID
                int maxPageId = 0;
                foreach (Page page in diagram.Pages)
                {
                    if (page.ID > maxPageId)
                        maxPageId = page.ID;
                }

                // Create a new blank page and assign a unique ID
                Page newPage = new Page();
                newPage.ID = maxPageId + 1;
                newPage.Name = "InsertedPage";

                // Add the new page to the diagram
                diagram.Pages.Add(newPage);

                // Move the newly added page to index 2 (third position)
                newPage.MoveTo(2);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}