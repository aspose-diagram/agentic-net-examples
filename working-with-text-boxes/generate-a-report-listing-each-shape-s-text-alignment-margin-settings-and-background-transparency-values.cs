using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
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
            reportBuilder.AppendLine("Shape Text Alignment, Margin Settings, and Background Transparency Report");
            reportBuilder.AppendLine("====================================================================");
            reportBuilder.AppendLine();

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve shape identifier
                    long shapeId = shape.ID;
                    string shapeName = shape.NameU ?? string.Empty;

                    // Text vertical alignment (Top, Middle, Bottom)
                    string verticalAlign = shape.TextBlock?.VerticalAlign?.Value.ToString() ?? "N/A";

                    // Margin values (in points)
                    double leftMargin = shape.TextBlock?.LeftMargin?.Value ?? double.NaN;
                    double rightMargin = shape.TextBlock?.RightMargin?.Value ?? double.NaN;
                    double topMargin = shape.TextBlock?.TopMargin?.Value ?? double.NaN;
                    double bottomMargin = shape.TextBlock?.BottomMargin?.Value ?? double.NaN;

                    // Background transparency (0.0 = opaque, 1.0 = fully transparent)
                    double bgTransparency = shape.TextBlock?.TextBkgndTrans?.Value ?? double.NaN;

                    // Build report line for the current shape
                    reportBuilder.AppendLine($"Shape ID: {shapeId}, Name: {shapeName}");
                    reportBuilder.AppendLine($"  Vertical Alignment : {verticalAlign}");
                    reportBuilder.AppendLine($"  Margins (pt)       : Left={leftMargin}, Right={rightMargin}, Top={topMargin}, Bottom={bottomMargin}");
                    reportBuilder.AppendLine($"  Background Transparency : {bgTransparency}");
                    reportBuilder.AppendLine();
                }
            }

            // Write the report to the output file
            File.WriteAllText(outputReportPath, reportBuilder.ToString());
            Console.WriteLine($"Report generated successfully at: {outputReportPath}");
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}