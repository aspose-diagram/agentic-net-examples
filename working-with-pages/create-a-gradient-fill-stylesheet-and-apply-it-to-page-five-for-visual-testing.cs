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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Create a new stylesheet for gradient fill
            StyleSheet gradientStyle = new StyleSheet();

            // Assign a unique ID and a name to the stylesheet
            gradientStyle.ID = diagram.StyleSheets.Count + 1;
            gradientStyle.Name = "GradientStyle";

            // Configure gradient fill on the stylesheet
            gradientStyle.Fill.FillPattern.Value = 25; // Gradient pattern
            gradientStyle.Fill.GradientFill.GradientEnabled.Value = BOOL.True; // Enable gradient
            gradientStyle.Fill.GradientFill.GradientDir.Value = 0; // Direction (0 = horizontal)

            // Clear any existing gradient stops
            gradientStyle.Fill.GradientFill.GradientStops.Clear();

            // Add gradient stops (red at start, blue at end)
            gradientStyle.Fill.GradientFill.GradientStops.Add(
                new DoubleValue(0, MeasureConst.NUM),
                new ColorValue("#FF0000", MeasureConst.Undefined));

            gradientStyle.Fill.GradientFill.GradientStops.Add(
                new DoubleValue(1, MeasureConst.NUM),
                new ColorValue("#0000FF", MeasureConst.Undefined));

            // Add the stylesheet to the diagram's collection
            diagram.StyleSheets.Add(gradientStyle);

            // Ensure the diagram has at least five pages
            if (diagram.Pages.Count < 5)
            {
                Console.Error.WriteLine("The diagram does not contain a fifth page.");
                return;
            }

            // Retrieve the fifth page (zero‑based index)
            Page pageFive = diagram.Pages[4];

            // Apply the gradient stylesheet to the page (text, line, fill styles)
            pageFive.ApplyStyle(gradientStyle.ID, gradientStyle.ID, gradientStyle.ID);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}