using System;
using System.IO;
using System.Text;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output HTML file with inline SVG
        string outputPath = "output.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare HTML content builder
                StringBuilder htmlBuilder = new StringBuilder();

                // Basic HTML header
                htmlBuilder.AppendLine("<!DOCTYPE html>");
                htmlBuilder.AppendLine("<html lang=\"en\">");
                htmlBuilder.AppendLine("<head>");
                htmlBuilder.AppendLine("<meta charset=\"UTF-8\">");
                htmlBuilder.AppendLine("<title>Visio Diagram Export</title>");
                htmlBuilder.AppendLine("</head>");
                htmlBuilder.AppendLine("<body>");

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];

                        // Generate a temporary SVG file path
                        string tempSvgPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".svg");

                        // Export the shape to SVG
                        SVGSaveOptions svgOptions = new SVGSaveOptions();
                        shape.ToSvg(tempSvgPath, svgOptions);

                        // Read SVG markup
                        string svgContent = File.ReadAllText(tempSvgPath);

                        // Embed SVG markup inline
                        htmlBuilder.AppendLine(svgContent);

                        // Clean up temporary file
                        try
                        {
                            File.Delete(tempSvgPath);
                        }
                        catch
                        {
                            // Ignore any errors during cleanup
                        }
                    }
                }

                // Close HTML tags
                htmlBuilder.AppendLine("</body>");
                htmlBuilder.AppendLine("</html>");

                // Write the final HTML to the output file
                File.WriteAllText(outputPath, htmlBuilder.ToString());
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}