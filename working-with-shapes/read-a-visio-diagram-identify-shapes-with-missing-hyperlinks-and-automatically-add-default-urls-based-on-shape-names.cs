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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape has a Hyperlinks collection
                        if (shape.Hyperlinks == null || shape.Hyperlinks.Count == 0)
                        {
                            // Determine a default URL based on the shape's name
                            string shapeName = !string.IsNullOrWhiteSpace(shape.NameU) ? shape.NameU : $"Shape{shape.ID}";
                            string defaultUrl = $"https://example.com/{shapeName}";

                            // Create a new hyperlink
                            Hyperlink link = new Hyperlink();
                            link.Name = "DefaultLink";
                            link.Address.Value = defaultUrl;
                            // Open in the same window
                            link.NewWindow.Value = BOOL.False;

                            // Add the hyperlink to the shape
                            shape.Hyperlinks.Add(link);
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}