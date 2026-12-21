using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page; add a new page if none exist.
                if (diagram.Pages.Count == 0)
                {
                    diagram.Pages.Add(new Page());
                }

                // Get the first page.
                Page page = diagram.Pages[0];

                // Add a rectangle shape at coordinates (2,2). The fourth argument indicates whether to calculate geometry; set to false.
                long shapeId = page.AddShape(2.0, 2.0, "Rectangle", false);

                // Retrieve the newly added shape using its ID.
                Shape shape = page.Shapes.GetShape(shapeId);

                // Assign a unique identifier to the shape (using the NameU property).
                shape.NameU = "UniqueShape_001";

                // Save the diagram to the specified output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Shape added and diagram saved successfully.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}