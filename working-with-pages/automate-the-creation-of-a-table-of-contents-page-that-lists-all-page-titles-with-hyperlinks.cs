using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Preserve the list of existing pages (excluding any future TOC page)
                var existingPages = new List<Page>();
                foreach (Page p in diagram.Pages)
                {
                    existingPages.Add(p);
                }

                // Create a new page for the Table of Contents
                Page tocPage = new Page();
                tocPage.Name = "Table of Contents";

                // Assign a unique ID to the new page
                int maxId = 0; // Page.ID is an int, so use int for maxId
                foreach (Page p in diagram.Pages)
                {
                    if (p.ID > maxId) maxId = p.ID;
                }
                tocPage.ID = maxId + 1;

                // Add the TOC page to the diagram
                diagram.Pages.Add(tocPage);

                // Layout parameters for TOC entries
                double startX = 0.5;   // Horizontal position (in inches)
                double startY = 0.5;   // Initial vertical position (in inches)
                double deltaY = 0.5;   // Space between entries (in inches)

                // Add a text shape for each existing page with a hyperlink
                for (int i = 0; i < existingPages.Count; i++)
                {
                    Page srcPage = existingPages[i];
                    double posY = startY + i * deltaY;

                    // Add a rectangle shape (can hold text) on the TOC page
                    long shapeId = tocPage.AddShape(startX, posY, "Rectangle", false);
                    Shape shape = tocPage.Shapes.GetShape(shapeId);

                    // Clear any existing text and set the displayed text to the source page's name
                    shape.Text.Value.Clear();
                    shape.Text.Value.Add(new Txt(srcPage.NameU));

                    // Create a hyperlink that points to the source page within the same document
                    Hyperlink link = new Hyperlink();
                    link.SubAddress.Value = srcPage.NameU;          // Target page name
                    link.NewWindow.Value = BOOL.False;             // Open in same window

                    // Attach the hyperlink to the shape
                    shape.Hyperlinks.Add(link);
                }

                // Save the modified diagram with the TOC page
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
