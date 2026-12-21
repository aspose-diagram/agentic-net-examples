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

        // Configuration: watermark rotation angle in degrees (adjust as needed)
        double watermarkRotationDegrees = 45.0;

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Convert degrees to radians for the TxtAngle cell
                double angleRadians = (Math.PI / 180.0) * watermarkRotationDegrees;

                // Add a watermark to each page
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Center the watermark on the page and make it cover the whole page
                    double pinX = pageWidth / 2.0;
                    double pinY = pageHeight / 2.0;
                    double width = pageWidth;
                    double height = pageHeight;

                    // Create a text shape that will serve as the watermark
                    Shape watermarkShape = page.AddText(pinX, pinY, width, height, "CONFIDENTIAL");

                    // Apply the rotation (in radians)
                    watermarkShape.TextXForm.TxtAngle.Value = angleRadians;

                    // Set a light gray foreground color (Visio color index 15)
                    watermarkShape.Fill.FillForegnd.Value = "15"; // color index as string

                    // Make the watermark semi‑transparent (70% transparent)
                    watermarkShape.Fill.FillForegndTrans.Value = 70;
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
