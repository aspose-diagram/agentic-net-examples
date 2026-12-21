using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define the output file path
        string outputPath = "output.vsdx";

        try
        {
            // Create a new blank diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page (page index 0)
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram does not contain any pages.");
                    return;
                }

                // Access the first page
                Page firstPage = diagram.Pages[0];

                // Configure page margins to 0.5 inches on all sides for the first page
                firstPage.PageSheet.PrintProps.PageLeftMargin.Value = 0.5;
                firstPage.PageSheet.PrintProps.PageRightMargin.Value = 0.5;
                firstPage.PageSheet.PrintProps.PageTopMargin.Value = 0.5;
                firstPage.PageSheet.PrintProps.PageBottomMargin.Value = 0.5;

                // Add a rectangle shape to the first page after setting margins
                // Diagram.AddShape(pinX, pinY, masterName, pageNumber) returns a shape ID (long)
                long shapeId = diagram.AddShape(1.0, 1.0, "Rectangle", 0);

                // Retrieve the created shape to modify its properties
                Shape shape = firstPage.Shapes.GetShape(shapeId);

                // Clear any existing text and add new text to the shape
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt("Sample Shape"));

                // Save the diagram to the specified output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}