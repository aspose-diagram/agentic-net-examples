using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        string outputPath = "output.vsdx";
        string outputSecondPath = "output2.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        // Create a reusable AutoSpaceOptions instance
        AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
        autoSpaceOptions.DistanceInHorizontal = 0.5; // horizontal spacing in inches
        autoSpaceOptions.DistanceInVertical = 0.5;   // vertical spacing in inches

        // Process the first diagram
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Apply auto-spacing to each page using the cached options
                foreach (Page page in diagram.Pages)
                {
                    page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing {inputPath}: {ex.Message}");
            return;
        }

        // Process the second diagram
        try
        {
            using (Diagram diagram = new Diagram(secondPath))
            {
                // Apply the same auto-spacing options
                foreach (Page page in diagram.Pages)
                {
                    page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
                }

                // Save the modified diagram
                diagram.Save(outputSecondPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing {secondPath}: {ex.Message}");
            return;
        }

        Console.WriteLine("Auto-spacing completed for both diagrams.");
    }
}