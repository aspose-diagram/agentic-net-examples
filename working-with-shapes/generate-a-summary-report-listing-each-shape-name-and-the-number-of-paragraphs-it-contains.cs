using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output report file path
        string outputReportPath = "report.txt";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare to write the summary report
            using (StreamWriter writer = new StreamWriter(outputReportPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve the shape's name (use NameU if available)
                        string shapeName = shape.NameU ?? string.Empty;

                        // Count the number of paragraphs in the shape
                        int paragraphCount = shape.Paras.Count;

                        // Write the shape name and paragraph count to the report
                        writer.WriteLine($"{shapeName}: {paragraphCount}");
                    }
                }
            }

            Console.WriteLine($"Summary report generated at: {outputReportPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}