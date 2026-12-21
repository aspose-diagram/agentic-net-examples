using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Print the shape's name (fallback to NameU if Name is empty)
                    string shapeName = !string.IsNullOrEmpty(shape.Name) ? shape.Name : shape.NameU;
                    Console.WriteLine($"Shape: {shapeName}");

                    // Check if the shape has any hyperlinks
                    if (shape.Hyperlinks != null && shape.Hyperlinks.Count > 0)
                    {
                        // Iterate through each hyperlink and print its URL
                        foreach (Aspose.Diagram.Hyperlink link in shape.Hyperlinks)
                        {
                            // The address is stored in the Address property (Value holds the URL string)
                            string url = link.Address?.Value ?? string.Empty;
                            Console.WriteLine($"  Hyperlink: {url}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("  No hyperlinks.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}