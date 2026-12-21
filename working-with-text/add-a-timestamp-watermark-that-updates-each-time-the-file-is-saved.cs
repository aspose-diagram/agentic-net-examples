using System;
using System.IO;
using Aspose.Diagram;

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
                // Iterate over each page to add a timestamp watermark
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Build the watermark text with the current timestamp
                    string watermarkText = $"Generated on {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

                    // Add a full‑page text shape as the watermark
                    // Parameters: pinX, pinY, width, height, text, fontName, fontColor, fontSize
                    Shape watermarkShape = page.AddText(
                        0,                     // pinX (left)
                        0,                     // pinY (top)
                        pageWidth,             // width (full page)
                        pageHeight,            // height (full page)
                        watermarkText,         // watermark content
                        "Calibri",             // font name
                        "#a5a5a5",             // font color (light gray)
                        0.25);                 // font size (in inches)

                    // Optional: send the watermark to the back of the page layers
                    // (not required for functionality, but keeps it unobtrusive)
                    // watermarkShape.ZOrder = ZOrderValue.Back; // Uncomment if ZOrder is needed and available
                }

                // Save the modified diagram; the timestamp will be updated on each save
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}