using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            bool hyperlinkSet = false;

            // Iterate through pages and shapes to find the first non-deleted shape
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del != BOOL.True)
                    {
                        Hyperlink link;

                        // Use existing hyperlink if present, otherwise create a new one
                        if (shape.Hyperlinks.Count > 0)
                        {
                            link = shape.Hyperlinks[0];
                        }
                        else
                        {
                            link = new Hyperlink();
                            shape.Hyperlinks.Add(link);
                        }

                        // Set the hyperlink address (example URL)
                        link.Address.Value = "https://example.com";

                        // Set the description which appears as a tooltip on mouse hover
                        link.Description.Value = "Tooltip text on hover";

                        // Optionally open the link in a new window
                        link.NewWindow.Value = BOOL.True;

                        hyperlinkSet = true;
                        break;
                    }
                }
                if (hyperlinkSet) break;
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}