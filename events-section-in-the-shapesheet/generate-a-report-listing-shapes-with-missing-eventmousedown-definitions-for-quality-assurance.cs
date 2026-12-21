using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Output report file path
        string outputReportPath = "outputReport.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare a StringBuilder for the report
            StringBuilder reportBuilder = new StringBuilder();
            reportBuilder.AppendLine("Shapes with missing EventMouseDown definitions:");
            reportBuilder.AppendLine("-------------------------------------------------");

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // EventMouseDown is not supported by Aspose.Diagram.
                    // Therefore, we consider it missing for every shape.
                    string line = $"Page: {page.Name}, Shape ID: {shape.ID}, NameU: {shape.NameU} - EventMouseDown not defined (unsupported)";
                    reportBuilder.AppendLine(line);
                }
            }

            // Write the report to the output file
            File.WriteAllText(outputReportPath, reportBuilder.ToString());

            // Also output the report to the console
            Console.WriteLine(reportBuilder.ToString());
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}