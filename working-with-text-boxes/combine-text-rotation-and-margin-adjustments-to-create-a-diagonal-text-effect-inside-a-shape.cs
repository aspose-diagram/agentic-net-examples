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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool shapeModified = false;

                // Iterate through pages and shapes to find the first non-deleted shape
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.False)
                        {
                            // Clear any existing text
                            shape.Text.Value.Clear();

                            // Add new diagonal text
                            shape.Text.Value.Add(new Txt("Diagonal Text"));

                            // Set text rotation to 45 degrees (convert to radians)
                            double angleDeg = 45.0;
                            double angleRad = (Math.PI / 180.0) * angleDeg;
                            shape.TextXForm.TxtAngle.Value = angleRad;

                            // Create a 4-point margin
                            DoubleValue margin = new DoubleValue(4, MeasureConst.PT);
                            shape.TextBlock.LeftMargin = margin;
                            shape.TextBlock.RightMargin = margin;
                            shape.TextBlock.TopMargin = margin;
                            shape.TextBlock.BottomMargin = margin;

                            shapeModified = true;
                            break; // Modify only the first suitable shape
                        }
                    }
                    if (shapeModified) break;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}