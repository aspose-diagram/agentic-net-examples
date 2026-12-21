using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output CSV report file
        string outputReportPath = "outputReport.csv";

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

            // Create the report file
            using (StreamWriter writer = new StreamWriter(outputReportPath))
            {
                // Write CSV header
                writer.WriteLine("ShapeID,Name,FillInherited,LineInherited");

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve shape ID and name
                        long shapeId = shape.ID;
                        string shapeName = shape.NameU;

                        // Determine fill inheritance status
                        bool fillInherited = shape.Fill.FillForegnd.Value == shape.InheritFill.FillForegnd.Value;

                        // Determine line inheritance status
                        bool lineInherited = shape.Line.LineColor.Value == shape.InheritLine.LineColor.Value;

                        // Write shape information to the report
                        writer.WriteLine($"{shapeId},{shapeName},{fillInherited},{lineInherited}");
                    }
                }
            }

            Console.WriteLine($"Report generated: {outputReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}