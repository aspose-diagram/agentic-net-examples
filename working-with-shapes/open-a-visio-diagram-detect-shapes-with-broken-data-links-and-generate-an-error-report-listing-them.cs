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
        // Output error report file
        string outputReportPath = "errorReport.txt";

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
                // List to hold error lines
                List<string> errorLines = new List<string>();

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Detect shapes that have a Data1 value (potential data link)
                        // In Visio, Data1, Data2, Data3 are custom string fields.
                        // If Data1 is not empty, we treat it as a linked shape.
                        if (!string.IsNullOrWhiteSpace(shape.Data1))
                        {
                            // Record the shape information
                            string line = $"Page: {page.NameU}, Shape NameU: {shape.NameU}, Data1: {shape.Data1}";
                            errorLines.Add(line);
                        }
                    }
                }

                // Write the report to the output file
                File.WriteAllLines(outputReportPath, errorLines);
                Console.WriteLine($"Error report generated: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}