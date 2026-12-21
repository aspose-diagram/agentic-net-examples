using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output PDF file path
        string outputPdfPath = "output.pdf";

        try
        {
            // Create a new empty diagram
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page to draw on
                if (diagram.Pages.Count == 0)
                {
                    // Determine the next page ID
                    int maxId = 0;
                    foreach (Page existingPage in diagram.Pages)
                    {
                        if (existingPage.ID > maxId)
                            maxId = existingPage.ID;
                    }

                    // Create and add a new blank page
                    Page newPage = new Page();
                    newPage.ID = maxId + 1;
                    newPage.Name = "Page-1";
                    diagram.Pages.Add(newPage);
                }

                // Reference the first page
                Page page = diagram.Pages[0];

                // Draw fifty circles with incremental radii
                // Each circle is drawn as an ellipse where width = height = 2 * radius
                // Position circles with an offset to reduce overlap
                for (int i = 1; i <= 50; i++)
                {
                    double radius = i;                     // Incremental radius
                    double pinX = i * 5;                    // X coordinate of the left side
                    double pinY = i * 5;                    // Y coordinate of the top side
                    double width = radius * 2;              // Width of the bounding rectangle
                    double height = radius * 2;             // Height of the bounding rectangle

                    // DrawEllipse expects (pinX, pinY, width, height)
                    page.DrawEllipse(pinX, pinY, width, height);
                }

                // Save the diagram as PDF
                diagram.Save(outputPdfPath, SaveFileFormat.Pdf);
            }

            Console.WriteLine($"Diagram with circles saved to PDF: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}