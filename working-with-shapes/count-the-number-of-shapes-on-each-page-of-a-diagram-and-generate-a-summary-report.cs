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

        // Verify that the input file exists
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
                // Prepare a StringWriter to build the report
                StringWriter reportWriter = new StringWriter();

                // Iterate through each page and count shapes
                int pageNumber = 1;
                foreach (Page page in diagram.Pages)
                {
                    // Count the shapes on the current page
                    int shapeCount = page.Shapes.Count;

                    // Write the count to the report
                    string line = $"Page {pageNumber}: {shapeCount} shape(s)";
                    Console.WriteLine(line);
                    reportWriter.WriteLine(line);

                    pageNumber++;
                }

                // Get the final report text
                string reportText = reportWriter.ToString();

                // Write the report to the output file
                File.WriteAllText(outputReportPath, reportText);
                Console.WriteLine($"Summary report saved to: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}