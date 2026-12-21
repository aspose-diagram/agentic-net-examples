using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the generated diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Determine the next page ID by finding the maximum existing ID
                int maxPageId = 0;
                foreach (Page existingPage in diagram.Pages)
                {
                    if (existingPage.ID > maxPageId)
                        maxPageId = existingPage.ID;
                }

                // Create a new page and assign a unique ID and name
                Page newPage = new Page();
                newPage.ID = maxPageId + 1; // ID is an int, so assign directly
                newPage.Name = "NewPage";

                // Add the new page to the diagram
                diagram.Pages.Add(newPage);

                // Define oval (ellipse) position and size (in inches)
                double pinX = 1.0;   // X coordinate of the upper-left corner
                double pinY = 1.0;   // Y coordinate of the upper-left corner
                double width = 2.0;  // Width of the oval
                double height = 1.5; // Height of the oval

                // Insert an oval shape (ellipse) onto the newly added page
                newPage.DrawEllipse(pinX, pinY, width, height);

                // Save the diagram to the specified output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}