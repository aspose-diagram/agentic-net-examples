using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output report file path
        string outputReportPath = "invalid_links_report.txt";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare a list to hold report lines
            var reportLines = new System.Collections.Generic.List<string>();
            bool anyInvalid = false;

            // Iterate through all pages
            for (int pageIdx = 0; pageIdx < diagram.Pages.Count; pageIdx++)
            {
                Page page = diagram.Pages[pageIdx];

                // Iterate through all shapes on the page
                for (int shapeIdx = 0; shapeIdx < page.Shapes.Count; shapeIdx++)
                {
                    Shape shape = page.Shapes[shapeIdx];

                    // Ensure the shape has a hyperlink collection
                    if (shape.Hyperlinks != null && shape.Hyperlinks.Count > 0)
                    {
                        // Iterate through each hyperlink
                        for (int linkIdx = 0; linkIdx < shape.Hyperlinks.Count; linkIdx++)
                        {
                            Hyperlink link = shape.Hyperlinks[linkIdx];
                            string address = link.Address?.Value ?? string.Empty;

                            // Validate URL format (must be absolute HTTP/HTTPS)
                            bool isValid = Uri.TryCreate(address, UriKind.Absolute, out Uri? uriResult) &&
                                           (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);

                            if (!isValid)
                            {
                                anyInvalid = true;
                                string line = $"Page {pageIdx + 1}, Shape ID {shape.ID}, Hyperlink \"{address}\" is invalid.";
                                reportLines.Add(line);
                            }
                        }
                    }
                }
            }

            // If no invalid links were found, add a friendly message
            if (!anyInvalid)
            {
                reportLines.Add("No invalid hyperlinks found.");
            }

            // Write the report to the output file
            File.WriteAllLines(outputReportPath, reportLines);
            Console.WriteLine($"Report generated: {outputReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}