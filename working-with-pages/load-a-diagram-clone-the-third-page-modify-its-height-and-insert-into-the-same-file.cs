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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Ensure there are at least three pages to clone
            if (diagram.Pages.Count < 3)
            {
                Console.Error.WriteLine("The diagram does not contain a third page to clone.");
                return;
            }

            // Retrieve the third page (zero‑based index)
            Page sourcePage = diagram.Pages[2];

            // Create a new page instance and copy the source page's content
            Page clonedPage = new Page();
            clonedPage.Copy(sourcePage);

            // Assign a unique ID to the cloned page
            int maxId = 0;
            foreach (Page p in diagram.Pages)
            {
                if (p.ID > maxId)
                    maxId = p.ID;
            }
            clonedPage.ID = maxId + 1;

            // Optionally give the cloned page a distinct name
            clonedPage.Name = "ClonedPage3";

            // Modify the height of the cloned page (example height: 11.0 inches)
            double newHeight = 11.0;
            clonedPage.PageSheet.PageProps.PageHeight.Value = newHeight;

            // Insert the cloned page into the diagram's pages collection
            diagram.Pages.Add(clonedPage);

            // Save the updated diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}