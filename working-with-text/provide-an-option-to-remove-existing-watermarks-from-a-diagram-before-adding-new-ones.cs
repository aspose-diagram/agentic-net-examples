using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ------------------------------------------------------------
                // Remove hidden information (optional, cleans up the file)
                // ------------------------------------------------------------
                diagram.RemoveHiddenInformation(
                    (int)(RemoveHiddenInfoItem.Shapes |
                          RemoveHiddenInfoItem.Masters |
                          RemoveHiddenInfoItem.Styles |
                          RemoveHiddenInfoItem.DataRecordSets |
                          RemoveHiddenInfoItem.PersonalInfo));

                // ------------------------------------------------------------
                // Remove existing watermark shapes (identified by text or high transparency)
                // ------------------------------------------------------------
                foreach (Page page in diagram.Pages)
                {
                    // Iterate over all shapes on the page
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip already deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape contains typical watermark text (case‑insensitive)
                        string shapeText = shape.Text.Value.ToString();
                        bool isWatermarkText = !string.IsNullOrWhiteSpace(shapeText) &&
                                               shapeText.IndexOf("confidential", StringComparison.OrdinalIgnoreCase) >= 0;

                        // Check if the shape has a high fill transparency (>= 0.5)
                        bool isTransparent = shape.Fill.FillForegndTrans.Value >= 0.5 ||
                                             shape.Fill.FillBkgndTrans.Value >= 0.5;

                        // If either condition is true, mark the shape for deletion
                        if (isWatermarkText || isTransparent)
                        {
                            shape.Del = BOOL.True;
                        }
                    }
                }

                // ------------------------------------------------------------
                // Add a new full‑page watermark text shape
                // ------------------------------------------------------------
                // Use the first page for the watermark
                Page firstPage = diagram.Pages[0];

                // Retrieve page dimensions (in inches)
                double pageWidth = firstPage.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = firstPage.PageSheet.PageProps.PageHeight.Value;

                // Add a text shape that covers the entire page.
                // Overload without font parameters (font can be set later if needed)
                Shape watermarkShape = firstPage.AddText(
                    pinX: 0,
                    pinY: 0,
                    width: pageWidth,
                    height: pageHeight,
                    text: "CONFIDENTIAL");

                // Optionally set the text shape to be semi‑transparent
                watermarkShape.Fill.FillForegndTrans.Value = 0.5;
                watermarkShape.Fill.FillBkgndTrans.Value = 0.5;

                // ------------------------------------------------------------
                // Save the modified diagram to the output file
                // ------------------------------------------------------------
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
