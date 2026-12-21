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

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the first page
            Page page = diagram.Pages[0];

            // Store original scaling values
            double originalScaleX = page.PageSheet.PrintProps.ScaleX.Value;
            double originalScaleY = page.PageSheet.PrintProps.ScaleY.Value;

            // Apply a different scaling factor
            page.PageSheet.PrintProps.ScaleX.Value = 0.5;
            page.PageSheet.PrintProps.ScaleY.Value = 0.5;

            // Reset scaling back to 1.0 (original size)
            page.PageSheet.PrintProps.ScaleX.Value = 1.0;
            page.PageSheet.PrintProps.ScaleY.Value = 1.0;

            // Validate that the scaling has been reset to the original values
            bool scaleXMatches = Math.Abs(page.PageSheet.PrintProps.ScaleX.Value - originalScaleX) < 1e-6;
            bool scaleYMatches = Math.Abs(page.PageSheet.PrintProps.ScaleY.Value - originalScaleY) < 1e-6;

            if (scaleXMatches && scaleYMatches)
            {
                Console.WriteLine("ScaleX and ScaleY have been successfully reset to original values.");
            }
            else
            {
                Console.Error.WriteLine("Scale reset validation failed.");
                Console.Error.WriteLine($"Expected ScaleX: {originalScaleX}, Actual: {page.PageSheet.PrintProps.ScaleX.Value}");
                Console.Error.WriteLine($"Expected ScaleY: {originalScaleY}, Actual: {page.PageSheet.PrintProps.ScaleY.Value}");
                // Optionally throw to indicate failure
                throw new Exception("Scale reset validation failed.");
            }

            // Save the diagram to verify no errors during save
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}