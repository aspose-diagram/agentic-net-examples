using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the diagram from the input file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Determine the current maximum page ID to assign unique IDs to new pages
                int maxPageId = 0;
                foreach (Page page in diagram.Pages)
                {
                    if (page.ID > maxPageId)
                        maxPageId = page.ID;
                }

                // Collect original pages to avoid modifying the collection during iteration
                List<Page> originalPages = new List<Page>();
                foreach (Page page in diagram.Pages)
                {
                    originalPages.Add(page);
                }

                // Duplicate each original page
                foreach (Page originalPage in originalPages)
                {
                    // Create a new page with a unique ID
                    int newId = ++maxPageId;
                    Page copiedPage = new Page(newId);

                    // Copy the contents of the original page into the new page
                    copiedPage.Copy(originalPage);

                    // Rename the copied page
                    copiedPage.Name = originalPage.Name + "_Copy";

                    // Add the copied page to the diagram
                    diagram.Pages.Add(copiedPage);
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}