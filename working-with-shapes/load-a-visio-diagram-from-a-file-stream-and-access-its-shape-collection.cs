using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Open a file stream for the Visio document.
            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Load the diagram from the stream inside a using block.
                using (Diagram diagram = new Diagram(stream))
                {
                    // Iterate through each page in the diagram.
                    foreach (Page page in diagram.Pages)
                    {
                        // Get the page's universal name (may be null).
                        string pageName = page.NameU ?? "Unnamed";

                        // Output page information.
                        Console.WriteLine($"Page {pageName} contains {page.Shapes.Count} shape(s).");

                        // Iterate through each shape on the current page.
                        foreach (Shape shape in page.Shapes)
                        {
                            // Retrieve basic shape information.
                            long shapeId = shape.ID;
                            string shapeName = shape.Name ?? "Unnamed";
                            string masterName = shape.Master != null ? shape.Master.Name ?? "Unnamed Master" : "No Master";

                            // Output shape details to the console.
                            Console.WriteLine($"  Shape ID: {shapeId}, Name: {shapeName}, Master: {masterName}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}