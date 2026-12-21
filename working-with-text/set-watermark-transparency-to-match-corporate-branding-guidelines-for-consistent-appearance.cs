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

            // Access the first page (assumes at least one page exists)
            Page page = diagram.Pages[0];

            // Retrieve page dimensions (in inches)
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

            // Add a full‑page text shape to act as a watermark
            // Position at (0,0) with the same width and height as the page
            Shape watermark = page.AddText(0, 0, pageWidth, pageHeight, "CONFIDENTIAL");

            // Ensure the text is present (in case AddText does not set it)
            watermark.Text.Value.Clear();
            watermark.Text.Value.Add(new Txt("CONFIDENTIAL"));

            // Set fill color to a light gray
            watermark.Fill.FillForegnd.Value = "#CCCCCC";

            // Set fill transparency (0.0 = opaque, 1.0 = fully transparent)
            // 0.5 corresponds to 50 % transparency
            watermark.Fill.FillForegndTrans.Value = 0.5;

            // Set line color to match fill color
            watermark.Line.LineColor.Value = "#CCCCCC";

            // Set line transparency to match fill transparency
            watermark.Line.LineColorTrans.Value = 0.5;

            // Optionally rotate the watermark for a typical diagonal style
            // Uncomment the following line to rotate 45 degrees
            // watermark.XForm.Angle.Value = 45.0;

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