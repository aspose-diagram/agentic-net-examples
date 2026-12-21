using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";

        // Output report file path
        string outputReportPath = "outputReport.txt";

        // Verify the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Open a StreamWriter for the summary report
                using (StreamWriter writer = new StreamWriter(outputReportPath))
                {
                    int pageIndex = 0;

                    // Iterate through each page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        int hyperlinkCount = 0;

                        // Iterate through each shape on the current page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Count hyperlinks only if the collection is present
                            if (shape.Hyperlinks != null)
                            {
                                hyperlinkCount += shape.Hyperlinks.Count;
                            }
                        }

                        // Retrieve the page name; if null or empty, use a default name
                        string pageName = !string.IsNullOrEmpty(page.Name) ? page.Name : $"Page{pageIndex + 1}";

                        // Build the report line
                        string line = $"Page {pageIndex + 1} ({pageName}): {hyperlinkCount} hyperlink(s)";

                        // Write the line to console and to the report file
                        Console.WriteLine(line);
                        writer.WriteLine(line);

                        pageIndex++;
                    }
                }

                Console.WriteLine($"Summary report saved to: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}