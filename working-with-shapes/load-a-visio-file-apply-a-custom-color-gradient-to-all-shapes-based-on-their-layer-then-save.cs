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

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Determine the first layer index the shape belongs to
                        int layerIndex = -1;
                        if (shape.LayerMem != null && shape.LayerMem.LayerMember != null)
                        {
                            string layerMember = shape.LayerMem.LayerMember.Value;
                            if (!string.IsNullOrEmpty(layerMember))
                            {
                                string[] parts = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                                if (parts.Length > 0 && int.TryParse(parts[0], out int idx))
                                    layerIndex = idx;
                            }
                        }

                        // Choose gradient colors based on layer index
                        string startColor;
                        string endColor;
                        switch (layerIndex)
                        {
                            case 0:
                                startColor = "#FF0000"; // Red
                                endColor = "#FFFF00";   // Yellow
                                break;
                            case 1:
                                startColor = "#0000FF"; // Blue
                                endColor = "#00FF00";   // Green
                                break;
                            case 2:
                                startColor = "#800080"; // Purple
                                endColor = "#FFC0CB";   // Pink
                                break;
                            default:
                                startColor = "#CCCCCC"; // Light gray
                                endColor = "#666666";   // Dark gray
                                break;
                        }

                        // Apply gradient fill to the shape
                        shape.Fill.FillPattern.Value = 25; // Gradient fill pattern
                        shape.Fill.GradientFill.GradientEnabled.Value = BOOL.True;
                        shape.Fill.GradientFill.GradientDir.Value = 0; // Left to right

                        // Clear existing gradient stops
                        shape.Fill.GradientFill.GradientStops.Clear();

                        // Add start color stop at position 0
                        shape.Fill.GradientFill.GradientStops.Add(
                            new DoubleValue(0, MeasureConst.NUM),
                            new ColorValue(startColor, MeasureConst.Undefined));

                        // Add end color stop at position 1
                        shape.Fill.GradientFill.GradientStops.Add(
                            new DoubleValue(1, MeasureConst.NUM),
                            new ColorValue(endColor, MeasureConst.Undefined));
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}