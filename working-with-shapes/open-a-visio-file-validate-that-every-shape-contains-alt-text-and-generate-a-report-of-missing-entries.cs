using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Output report file path (must contain the word 'output')
        string outputReportPath = "output_report.txt";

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

            // Prepare the report writer
            using (StreamWriter writer = new StreamWriter(outputReportPath, false))
            {
                writer.WriteLine("Shapes missing Alt text report");
                writer.WriteLine($"Generated on: {DateTime.Now}");
                writer.WriteLine(new string('=', 50));

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve Alt text (comment) if present
                        string altText = shape.Misc?.Comment?.Value ?? string.Empty;

                        // If Alt text is missing or whitespace, record it
                        if (string.IsNullOrWhiteSpace(altText))
                        {
                            string pageName = page.NameU ?? "UnnamedPage";
                            string shapeName = shape.NameU ?? "UnnamedShape";
                            writer.WriteLine($"Page: {pageName}, Shape ID: {shape.ID}, Shape Name: {shapeName} - Missing Alt text");
                        }
                    }
                }

                writer.WriteLine(new string('=', 50));
                writer.WriteLine("Report generation completed.");
            }

            Console.WriteLine($"Report saved to: {outputReportPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}