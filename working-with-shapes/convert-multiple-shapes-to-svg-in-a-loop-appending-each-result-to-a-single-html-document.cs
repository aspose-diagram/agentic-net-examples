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
        // Output HTML file that will contain all SVGs
        string outputPath = "output.html";
        // Temporary folder to store individual SVG files
        string tempFolder = "tempSvg";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure temporary folder exists
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare HTML content builder
            StringBuilder htmlBuilder = new StringBuilder();
            htmlBuilder.AppendLine("<!DOCTYPE html>");
            htmlBuilder.AppendLine("<html>");
            htmlBuilder.AppendLine("<head>");
            htmlBuilder.AppendLine("<meta charset=\"UTF-8\">");
            htmlBuilder.AppendLine("<title>Combined SVGs</title>");
            htmlBuilder.AppendLine("</head>");
            htmlBuilder.AppendLine("<body>");

            // Iterate through all pages
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    try
                    {
                        // Define temporary SVG file path for the current shape
                        string tempSvgPath = Path.Combine(tempFolder, $"shape_{shape.ID}.svg");

                        // Export the shape to SVG using default options
                        SVGSaveOptions svgOptions = new SVGSaveOptions();
                        shape.ToSvg(tempSvgPath, svgOptions);

                        // Read the generated SVG content
                        string svgContent = File.ReadAllText(tempSvgPath);

                        // Append SVG content to the HTML body
                        htmlBuilder.AppendLine(svgContent);

                        // Optionally delete the temporary SVG file
                        File.Delete(tempSvgPath);
                    }
                    catch (Exception exShape)
                    {
                        Console.Error.WriteLine($"Error processing shape ID {shape.ID}: {exShape.Message}");
                    }
                }
            }

            // Close HTML tags
            htmlBuilder.AppendLine("</body>");
            htmlBuilder.AppendLine("</html>");

            // Write the combined HTML to the output file
            File.WriteAllText(outputPath, htmlBuilder.ToString());
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}