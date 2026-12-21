using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        // Output Visio file
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Ensure the page has at least one shape
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Retrieve the first shape on the page
                Shape shape = null;
                foreach (Shape s in page.Shapes)
                {
                    shape = s;
                    break;
                }

                if (shape == null)
                {
                    Console.Error.WriteLine("Failed to retrieve a shape from the page.");
                    return;
                }

                // Create a new hyperlink that points to a specific page within the diagram
                Hyperlink link = new Hyperlink();
                // Set a description for the hyperlink (optional)
                link.Description.Value = "Navigate to Page 2";
                // Set the subaddress to the target page name (e.g., "Page-2")
                link.SubAddress.Value = "Page-2";
                // Optionally, set the address to an empty string to indicate internal navigation
                link.Address.Value = "";

                // Add the hyperlink to the shape's hyperlink collection
                shape.Hyperlinks.Add(link);

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}