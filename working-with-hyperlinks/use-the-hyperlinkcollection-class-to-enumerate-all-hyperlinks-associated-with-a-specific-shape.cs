using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Access the first page
                Page page = diagram.Pages[0];

                // Ensure the page contains at least one shape
                if (page.Shapes.Count == 0)
                {
                    Console.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Select a specific shape (first shape on the page)
                Shape shape = page.Shapes[0];

                // Verify the shape has a Hyperlinks collection
                if (shape.Hyperlinks == null || shape.Hyperlinks.Count == 0)
                {
                    Console.WriteLine($"Shape ID {shape.ID} has no hyperlinks.");
                    return;
                }

                // Enumerate all hyperlinks associated with the shape
                Console.WriteLine($"Hyperlinks for shape ID {shape.ID}:");
                foreach (Hyperlink link in shape.Hyperlinks)
                {
                    // Retrieve hyperlink properties (cell-based values require .Value)
                    string name = link.Name ?? string.Empty;
                    string address = link.Address?.Value ?? string.Empty;
                    string subAddress = link.SubAddress?.Value ?? string.Empty;
                    string description = link.Description?.Value ?? string.Empty;
                    string openInNewWindow = (link.NewWindow?.Value == BOOL.True) ? "True" : "False";

                    // Output hyperlink information
                    Console.WriteLine($"Name: {name}");
                    Console.WriteLine($"Address: {address}");
                    Console.WriteLine($"SubAddress: {subAddress}");
                    Console.WriteLine($"Description: {description}");
                    Console.WriteLine($"OpenInNewWindow: {openInNewWindow}");
                    Console.WriteLine("---");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}