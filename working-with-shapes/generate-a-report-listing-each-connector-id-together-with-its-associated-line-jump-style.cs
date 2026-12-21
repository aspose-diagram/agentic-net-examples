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
        string outputReportPath = "outputReport.txt";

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
                // Prepare the report writer
                using (StreamWriter writer = new StreamWriter(outputReportPath, false))
                {
                    writer.WriteLine("ConnectorID\tLineJumpStyle");

                    // Iterate through all pages
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through all shapes on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Identify connector shapes (1‑D lines)
                            if (shape.OneD)
                            {
                                // Determine the line jump style; default to Undefined if not set
                                ConLineJumpStyleValue jumpStyle = ConLineJumpStyleValue.Undefined;
                                if (shape.Layout != null && shape.Layout.ConLineJumpStyle != null)
                                {
                                    jumpStyle = shape.Layout.ConLineJumpStyle.Value;
                                }

                                // Write connector ID and its jump style to the report
                                writer.WriteLine($"{shape.ID}\t{jumpStyle}");
                            }
                        }
                    }
                }

                Console.WriteLine($"Report generated successfully at: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}