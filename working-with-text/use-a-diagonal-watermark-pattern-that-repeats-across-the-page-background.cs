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

            // Access the first page (you can extend to all pages if needed)
            Page page = diagram.Pages[0];

            // Retrieve page dimensions (in inches)
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

            // Watermark settings
            string watermarkText = "CONFIDENTIAL";
            string fontName = "Arial";
            string fontColor = "#C0C0C0"; // Light gray
            double fontSize = 0.5; // Size in inches
            double rotationAngle = 45.0; // Diagonal rotation
            double shapeWidth = 2.0; // Approximate width of the text box
            double shapeHeight = 0.5; // Approximate height of the text box

            // Define spacing between watermark instances
            double stepX = pageWidth / 4.0;
            double stepY = pageHeight / 4.0;

            // Loop over the page area and add watermark shapes
            for (double y = 0; y < pageHeight; y += stepY)
            {
                for (double x = 0; x < pageWidth; x += stepX)
                {
                    // Add a text shape at the calculated position
                    Shape wmShape = page.AddText(x, y, shapeWidth, shapeHeight, watermarkText, fontName, fontColor, fontSize);

                    // Rotate the shape to create a diagonal watermark
                    wmShape.XForm.Angle.Value = rotationAngle;

                    // Set semi‑transparent fill for the text background (optional)
                    wmShape.Fill.FillForegndTrans.Value = 0.8; // 80% transparent
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}