using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new stylesheet
                StyleSheet styleSheet = new StyleSheet();

                // Assign a unique ID for the stylesheet
                styleSheet.ID = diagram.StyleSheets.Count + 1;

                // Set the fill pattern to solid (value 1)
                styleSheet.Fill.FillPattern.Value = 1;

                // Set the fill foreground color to light gray
                styleSheet.Fill.FillForegnd.Value = "#D3D3D3";

                // Add the stylesheet to the diagram's collection
                diagram.StyleSheets.Add(styleSheet);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}