using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the output Visio file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            Diagram diagram = new Diagram();

            // Add a new page to the diagram.
            Page page = new Page();
            diagram.Pages.Add(page);

            // Define rectangle position (PinX, PinY) and size (Width, Height).
            double pinX = 2.0;
            double pinY = 2.0;
            double width = 4.0;
            double height = 2.0;

            // Draw a rectangle shape on the page.
            long shapeId = page.DrawRectangle(pinX, pinY, width, height);

            // Retrieve the created shape by its ID.
            Shape shape = page.Shapes.GetShape(shapeId);

            // Add display text to the rectangle.
            shape.Text.Value.Add(new Txt("Visit Aspose"));

            // Create a hyperlink that points to the specified website.
            Hyperlink link = new Hyperlink();
            link.Name = "WebLink";
            link.Address.Value = "https://www.aspose.com";
            // Open the link in a new window/tab.
            link.NewWindow.Value = BOOL.True;

            // Attach the hyperlink to the shape.
            shape.Hyperlinks.Add(link);

            // Save the diagram to the output file in VSDX format.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}