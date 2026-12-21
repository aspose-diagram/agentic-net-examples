using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths.
        string inputPath = "input.vsdx";
        string backupPath = "backup.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input diagram exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the original diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Save a backup copy before any modifications.
                diagram.Save(backupPath, SaveFileFormat.Vsdx);

                // Get the active page where the watermark will be added.
                Page page = diagram.ActivePage;

                // Retrieve page dimensions (in inches).
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Add a full‑page text shape as a watermark.
                // Parameters: pinX, pinY, width, height, text, fontName, fontColor (hex), fontSize (in inches).
                Shape watermark = page.AddText(
                    0.0,
                    0.0,
                    pageWidth,
                    pageHeight,
                    "Watermark",
                    "Calibri",
                    "#a5a5a5",
                    0.25); // ~18pt

                // Optionally, you could modify the watermark shape further here (e.g., rotation, transparency).

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
