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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new blank page for the index
                Page indexPage = new Page();
                indexPage.Name = "Index";

                // Add the index page to the diagram
                diagram.Pages.Add(indexPage);

                // Move the index page to the beginning (position 0)
                indexPage.MoveTo(0);

                // Starting coordinates for the first entry on the index page
                double startX = 1.0;          // inches from left
                double startY = 1.0;          // inches from top
                double entryWidth = 5.0;      // width of the text box
                double lineHeight = 0.4;      // height of each entry
                double lineSpacing = 0.1;     // space between entries

                // Iterate through all pages to build the index
                for (int pageIdx = 0; pageIdx < diagram.Pages.Count; pageIdx++)
                {
                    // Skip the index page itself (now at position 0)
                    if (pageIdx == 0) continue;

                    Page page = diagram.Pages[pageIdx];
                    int pageNumber = pageIdx + 1; // Visio page numbers are 1‑based

                    // Iterate through shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ignore deleted shapes
                        if (shape.Del == BOOL.True) continue;

                        // Build the index entry text
                        string entryText = $"{shape.NameU} - Page {pageNumber}";

                        // Add a text shape for this entry on the index page
                        indexPage.AddText(startX, startY, entryWidth, lineHeight, entryText);

                        // Move to the next line position
                        startY += lineHeight + lineSpacing;
                    }
                }

                // Save the modified diagram with the prepended index page
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}