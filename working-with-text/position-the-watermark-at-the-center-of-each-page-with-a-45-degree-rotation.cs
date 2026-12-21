using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page to add a centered, rotated watermark
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Calculate the center point of the page
                    double centerX = pageWidth / 2.0;
                    double centerY = pageHeight / 2.0;

                    // Add a full‑page text shape that will serve as the watermark
                    // Parameters: pinX, pinY, width, height, text, font name, font color (hex), font size (in inches)
                    Shape watermarkShape = page.AddText(
                        centerX,
                        centerY,
                        pageWidth,
                        pageHeight,
                        "Watermark",
                        "Arial",
                        "#CCCCCC",
                        0.5); // 0.5 inches ≈ 36 points

                    // Rotate the text 45 degrees (Visio expects radians)
                    double angleDegrees = 45.0;
                    double angleRadians = (Math.PI / 180.0) * angleDegrees;
                    watermarkShape.TextXForm.TxtAngle.Value = angleRadians;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}