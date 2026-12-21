using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page to work with.
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Use the first page.
            Page page = diagram.Pages[0];

            // Add a simple rectangle shape to the page.
            // Parameters: pinX, pinY, width, height, master name, page index.
            long shapeId = diagram.AddShape(2.0, 2.0, 2.0, 1.0, "Rectangle", 0);

            // Retrieve the newly added shape.
            Shape shape = page.Shapes.GetShape(shapeId);
            if (shape == null)
            {
                Console.Error.WriteLine("Failed to retrieve the newly added shape.");
                return;
            }

            // Create a new hyperlink instance and set its properties.
            Hyperlink link = new Hyperlink();
            link.Name = "ExampleLink";
            link.Address.Value = "https://www.example.com";
            link.SubAddress.Value = "Page-2";

            // Add the hyperlink to the shape's collection.
            shape.Hyperlinks.Add(link);

            // Configure the hyperlink to open in the same window.
            link.NewWindow.Value = BOOL.False;

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}