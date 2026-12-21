using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output report file
        string outputReportPath = "report.txt";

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
                // Prepare report lines with header
                List<string> reportLines = new List<string>();
                reportLines.Add("Page Name,Shape Count,Connector Count");

                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page name
                    string pageName = page.Name;

                    // Total number of shapes on the page
                    int shapeCount = page.Shapes.Count;

                    // Count connector shapes (1‑D shapes)
                    int connectorCount = 0;
                    foreach (Shape shape in page.Shapes)
                    {
                        // shape.OneD is a native bool, not a BOOL enum
                        if (shape.OneD)
                        {
                            connectorCount++;
                        }
                    }

                    // Add summary line for the current page
                    reportLines.Add($"{pageName},{shapeCount},{connectorCount}");
                }

                // Write the summary report to the output file
                File.WriteAllLines(outputReportPath, reportLines);
                Console.WriteLine($"Report generated: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}