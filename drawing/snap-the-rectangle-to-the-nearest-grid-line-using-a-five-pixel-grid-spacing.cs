using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

        // Define grid spacing (same units as shape coordinates)
        double gridSpacing = 5.0;

        try
        {
            // Load the diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];

                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify rectangle shapes by master name
                        if (shape.Master != null && shape.Master.Name == "Rectangle")
                        {
                            // Snap PinX to nearest grid line
                            double originalPinX = shape.XForm.PinX.Value;
                            double snappedPinX = Math.Round(originalPinX / gridSpacing) * gridSpacing;
                            shape.XForm.PinX.Value = snappedPinX;

                            // Snap PinY to nearest grid line
                            double originalPinY = shape.XForm.PinY.Value;
                            double snappedPinY = Math.Round(originalPinY / gridSpacing) * gridSpacing;
                            shape.XForm.PinY.Value = snappedPinY;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}