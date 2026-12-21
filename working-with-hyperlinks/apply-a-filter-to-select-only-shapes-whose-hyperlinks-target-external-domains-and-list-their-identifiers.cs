using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages in the diagram
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Ensure the shape has a Hyperlinks collection
                    if (shape.Hyperlinks != null)
                    {
                        bool hasExternalLink = false;

                        // Examine each hyperlink attached to the shape
                        foreach (Aspose.Diagram.Hyperlink link in shape.Hyperlinks)
                        {
                            // Guard against null hyperlink or address
                            if (link != null && link.Address != null && link.Address.Value != null)
                            {
                                string address = link.Address.Value;

                                // Check if the address starts with http:// or https:// (external domain)
                                if (address.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                                    address.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                                {
                                    hasExternalLink = true;
                                    break; // No need to check further hyperlinks for this shape
                                }
                            }
                        }

                        // If an external hyperlink was found, output the shape identifier
                        if (hasExternalLink)
                        {
                            Console.WriteLine($"Shape ID: {shape.ID}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}