using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Domain strings to replace
        string oldDomain = "old.com";
        string newDomain = "new.com";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape has a Hyperlinks collection
                    if (shape.Hyperlinks != null)
                    {
                        // Iterate through each hyperlink in the shape
                        for (int i = 0; i < shape.Hyperlinks.Count; i++)
                        {
                            Hyperlink link = shape.Hyperlinks[i];

                            // Check if the hyperlink address contains the old domain
                            if (link.Address != null && link.Address.Value != null && link.Address.Value.Contains(oldDomain))
                            {
                                // Replace old domain with new domain
                                link.Address.Value = link.Address.Value.Replace(oldDomain, newDomain);
                            }
                        }
                    }
                }
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}