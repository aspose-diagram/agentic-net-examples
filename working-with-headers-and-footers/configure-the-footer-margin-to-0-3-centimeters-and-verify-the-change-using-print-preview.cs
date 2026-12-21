using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output preview image file
        string previewPath = "preview.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Convert 0.3 centimeters to inches (1 cm = 0.393701 inches)
                double centimeters = 0.3;
                double inches = centimeters * 0.393701;

                // Set the footer margin (in inches)
                diagram.HeaderFooter.FooterMargin.Value = inches;

                // Verify the margin was set by outputting the value
                Console.WriteLine($"Footer margin set to {diagram.HeaderFooter.FooterMargin.Value} inches.");

                // Create image save options for a PNG preview of the first page
                ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                imgOptions.PageIndex = 0;   // first page (zero‑based)
                imgOptions.PageCount = 1;   // only one page for preview

                // Save the preview image (acts as a print preview substitute)
                diagram.Save(previewPath, imgOptions);
                Console.WriteLine($"Print preview saved to {previewPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}