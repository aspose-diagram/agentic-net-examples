using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output Visio file path
        string outputPath = "output.vsdx";

        try
        {
            // Create a new diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page; add a new page if the diagram is empty
                if (diagram.Pages.Count == 0)
                {
                    // Determine a new page ID (start with 1)
                    int newPageId = 1;
                    // Create the page and add it to the collection
                    Page newPage = new Page(newPageId);
                    diagram.Pages.Add(newPage);
                }

                // Reference the first page (the newly created one if it was empty)
                Page page = diagram.Pages[0];

                // Draw an oval (ellipse) on the page; returns the shape ID
                // Parameters: pinX, pinY, width, height
                long shapeId = page.DrawEllipse(1.0, 1.0, 2.0, 2.0);

                // Retrieve the shape object using the returned ID
                Shape shape = page.Shapes.GetShape(shapeId);

                // Lock the shape's position to prevent movement
                shape.Protection.LockMoveX.Value = BOOL.True;
                shape.Protection.LockMoveY.Value = BOOL.True;

                // Optionally lock other aspects to fully protect the shape
                shape.Protection.LockWidth.Value = BOOL.True;
                shape.Protection.LockHeight.Value = BOOL.True;
                shape.Protection.LockRotate.Value = BOOL.True;
                shape.Protection.LockVtxEdit.Value = BOOL.True;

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