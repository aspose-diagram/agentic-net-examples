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

            // Get the first (current) page
            Page page = diagram.Pages[0];

            // Create a new layer for the watermark
            Layer watermarkLayer = new Layer();
            watermarkLayer.Name.Value = "WatermarkLayer";
            watermarkLayer.Visible.Value = BOOL.True;
            watermarkLayer.Print.Value = BOOL.True;
            watermarkLayer.Lock.Value = BOOL.False;
            watermarkLayer.IsColorChecked = BOOL.False;

            // Add the layer to the page's layer collection
            page.PageSheet.Layers.Add(watermarkLayer);

            // Retrieve page dimensions
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

            // Add a full‑page text shape as the watermark
            // Font color "#a5a5a5" gives a light gray appearance (simulating semi‑transparency)
            Shape watermarkShape = page.AddText(
                0,                     // pinX (left)
                0,                     // pinY (bottom)
                pageWidth,             // width
                pageHeight,            // height
                "CONFIDENTIAL",        // watermark text
                "Calibri",             // font name
                "#a5a5a5",             // font color
                72);                   // font size

            // Assign the watermark shape to the newly created layer
            watermarkShape.LayerMem.LayerMember.Value = watermarkLayer.IX.ToString();

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}