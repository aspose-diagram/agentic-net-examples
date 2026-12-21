using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for generated SVG files
        string outputFolder = "output";
        // Output HTML file that will embed the SVGs
        string outputHtmlPath = "output.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare HTML content builder
                var htmlBuilder = new System.Text.StringBuilder();
                htmlBuilder.AppendLine("<!DOCTYPE html>");
                htmlBuilder.AppendLine("<html>");
                htmlBuilder.AppendLine("<head>");
                htmlBuilder.AppendLine("<meta charset=\"utf-8\"/>");
                htmlBuilder.AppendLine("<title>Visio Diagram with SVG Shapes</title>");
                htmlBuilder.AppendLine("</head>");
                htmlBuilder.AppendLine("<body>");

                // Iterate through each page
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];
                    htmlBuilder.AppendLine($"<h2>Page {pageIndex + 1}</h2>");

                    // Iterate through each shape on the page
                    for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
                    {
                        Shape shape = page.Shapes[shapeIndex];

                        // Define a unique SVG file name for the shape
                        string svgFileName = $"page{pageIndex}_shape{shapeIndex}.svg";
                        string svgPath = Path.Combine(outputFolder, svgFileName);

                        // Export the shape to SVG
                        try
                        {
                            SVGSaveOptions svgOptions = new SVGSaveOptions();
                            shape.ToSvg(svgPath, svgOptions);
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine($"Failed to export shape {shape.ID} on page {pageIndex}: {ex.Message}");
                            continue;
                        }

                        // Read the generated SVG content
                        string svgContent;
                        try
                        {
                            svgContent = File.ReadAllText(svgPath);
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine($"Failed to read SVG file {svgPath}: {ex.Message}");
                            continue;
                        }

                        // Embed the SVG directly into the HTML
                        htmlBuilder.AppendLine("<div style=\"display:inline-block;margin:5px;\">");
                        htmlBuilder.AppendLine(svgContent);
                        htmlBuilder.AppendLine("</div>");
                    }
                }

                // Close HTML tags
                htmlBuilder.AppendLine("</body>");
                htmlBuilder.AppendLine("</html>");

                // Write the final HTML file
                try
                {
                    File.WriteAllText(outputHtmlPath, htmlBuilder.ToString());
                    Console.WriteLine($"HTML file with embedded SVGs created at: {outputHtmlPath}");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to write HTML file: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}