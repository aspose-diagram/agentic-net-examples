using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing metadata.
        string inputPath = "input.vsdx";
        // Output Visio file with updated watermark.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Default watermark text if metadata is missing.
                string watermarkText = "Default Watermark";

                // Retrieve watermark text from custom document properties.
                foreach (CustomProp prop in diagram.DocumentProps.CustomProps)
                {
                    if (prop.Name == "WatermarkText")
                    {
                        // The custom value for a string property is stored in ValueString.
                        watermarkText = prop.CustomValue.ValueString;
                        break;
                    }
                }

                // Iterate through all pages and add a full‑page watermark.
                foreach (Page page in diagram.Pages)
                {
                    // Get page dimensions.
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Add the watermark text covering the entire page.
                    // Parameters: pinX, pinY, width, height, text, fontName, fontColor, fontSize.
                    page.AddText(0, 0, pageWidth, pageHeight, watermarkText, "Calibri", "#a5a5a5", 0.25);
                }

                // Save the updated diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}