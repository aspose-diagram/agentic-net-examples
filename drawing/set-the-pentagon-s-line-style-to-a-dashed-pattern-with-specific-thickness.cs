using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Define the desired line thickness (in inches)
                double lineThickness = 0.03;

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify pentagon shapes by master name
                        if (shape.Master != null && shape.Master.Name == "Pentagon")
                        {
                            // Set line pattern to dashed
                            shape.Line.LinePattern.Value = LinePatternValue.Dash;

                            // Set line thickness
                            shape.Line.LineWeight.Value = lineThickness;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            }
        }
    }
}