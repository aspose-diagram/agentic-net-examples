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

            // Define a proportional factor (line weight per inch of page height)
            const double weightPerInch = 0.01; // Adjust as needed for visual consistency

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Retrieve the page height in inches
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Calculate the desired line weight for this page
                double targetLineWeight = pageHeight * weightPerInch;

                // Iterate through all shapes on the page
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Process only 1-D connector shapes
                    if (shape.OneD)
                    {
                        // Set the line thickness proportionally to the page height
                        shape.Line.LineWeight.Value = targetLineWeight;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}