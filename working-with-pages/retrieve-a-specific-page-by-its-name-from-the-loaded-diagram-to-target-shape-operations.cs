using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Name of the page to retrieve
        string targetPageName = "Page-1";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the specified file
            Diagram diagram = new Diagram(inputPath);

            // Retrieve the page by its name
            Page page = diagram.Pages.GetPage(targetPageName);

            // Check if the page was found
            if (page == null)
            {
                Console.Error.WriteLine($"Page with name \"{targetPageName}\" not found.");
                return;
            }

            // Output basic page information
            Console.WriteLine($"Page found: Name = {page.Name}, ID = {page.ID}");

            // Iterate through shapes on the retrieved page and display their IDs and names
            foreach (Shape shape in page.Shapes)
            {
                // Shape.NameU holds the universal name of the shape
                string shapeName = shape.NameU ?? "<no name>";
                Console.WriteLine($"Shape ID: {shape.ID}, NameU: {shapeName}");
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or runtime errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}