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
            // Load the source diagram
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Create a new empty diagram
                Diagram targetDiagram = new Diagram();

                // Copy masters from source to target
                foreach (Master master in sourceDiagram.Masters)
                {
                    targetDiagram.Masters.Add(master);
                }

                // Copy style sheets from source to target
                foreach (StyleSheet styleSheet in sourceDiagram.StyleSheets)
                {
                    targetDiagram.StyleSheets.Add(styleSheet);
                }

                // Determine the current maximum page ID (if any)
                int maxPageId = 0;
                foreach (Page page in targetDiagram.Pages)
                {
                    if (page.ID > maxPageId)
                        maxPageId = page.ID;
                }

                // Insert three blank pages at the beginning
                for (int i = 1; i <= 3; i++)
                {
                    Page blankPage = new Page();
                    blankPage.Name = $"BlankPage{i}";
                    maxPageId++;
                    blankPage.ID = maxPageId;
                    targetDiagram.Pages.Add(blankPage);
                }

                // Append original pages after the blank pages
                foreach (Page srcPage in sourceDiagram.Pages)
                {
                    // Clone the source page by creating a new Page and copying its content
                    Page newPage = new Page();
                    // Copy page properties
                    newPage.Name = srcPage.Name;
                    newPage.PageSheet.Copy(srcPage.PageSheet);
                    // Copy shapes
                    foreach (Shape shape in srcPage.Shapes)
                    {
                        // Add shape to the new page (preserving the shape ID)
                        long shapeId = newPage.Shapes.Add(shape);
                        // Retrieve the added shape to ensure it's part of the page
                        Shape addedShape = newPage.Shapes.GetShape(shapeId);
                        // Copy shape's geometry and other properties if needed (basic copy)
                        addedShape.Copy(shape);
                    }

                    // Assign a new unique ID
                    maxPageId++;
                    newPage.ID = maxPageId;

                    // Add the copied page to the target diagram
                    targetDiagram.Pages.Add(newPage);
                }

                // Save the modified diagram with the inserted blank pages
                targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}