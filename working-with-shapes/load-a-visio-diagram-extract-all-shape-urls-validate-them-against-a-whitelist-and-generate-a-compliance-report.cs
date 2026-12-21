using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output report path
        string inputPath = "input.vsdx";
        string outputReportPath = "compliance_report.txt";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define a whitelist of allowed URL prefixes
        List<string> whitelist = new List<string>
        {
            "https://trusted.com",
            "http://example.org"
        };

        // Prepare a list to collect report lines
        List<string> reportLines = new List<string>();
        reportLines.Add("ShapeID,PageName,URL,Compliant");

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Process hyperlinks attached to the shape, if any
                        if (shape.Hyperlinks != null && shape.Hyperlinks.Count > 0)
                        {
                            foreach (Hyperlink link in shape.Hyperlinks)
                            {
                                // Retrieve the URL from the hyperlink cell
                                string url = link.Address?.Value ?? string.Empty;
                                bool isCompliant = false;

                                if (!string.IsNullOrEmpty(url))
                                {
                                    // Validate the URL against the whitelist (case‑insensitive)
                                    isCompliant = whitelist.Any(w => url.StartsWith(w, StringComparison.OrdinalIgnoreCase));
                                }

                                // Add a line to the report
                                string line = $"{shape.ID},{page.Name},{url},{isCompliant}";
                                reportLines.Add(line);
                            }
                        }
                    }
                }
            }

            // Write the compliance report to the output file
            File.WriteAllLines(outputReportPath, reportLines);
            Console.WriteLine($"Compliance report generated: {outputReportPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}