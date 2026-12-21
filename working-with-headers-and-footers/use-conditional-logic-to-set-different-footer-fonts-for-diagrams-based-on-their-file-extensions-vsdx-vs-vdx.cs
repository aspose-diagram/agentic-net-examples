using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (default to a VSDX file)
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Determine the file extension (lowercase) to decide which font to apply
        string extension = Path.GetExtension(inputPath).ToLowerInvariant();

        // Load the diagram inside a try/catch block
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Configure footer font based on the diagram type
        try
        {
            HeaderFooterFont footerFont = diagram.HeaderFooter.HeaderFooterFont;

            if (extension == ".vsdx")
            {
                // VSDX: use Arial, 12pt, bold
                footerFont.FaceName = "Arial";
                footerFont.Height = 12;
                footerFont.Weight = 700; // Bold
                footerFont.Italic = BOOL.False;
                footerFont.Underline = BOOL.False;
                footerFont.StrikeOut = BOOL.False;
            }
            else if (extension == ".vdx")
            {
                // VDX: use Times New Roman, 10pt, regular
                footerFont.FaceName = "Times New Roman";
                footerFont.Height = 10;
                footerFont.Weight = 400; // Regular
                footerFont.Italic = BOOL.False;
                footerFont.Underline = BOOL.False;
                footerFont.StrikeOut = BOOL.False;
            }
            else
            {
                // Unknown extension: apply a default font
                footerFont.FaceName = "Calibri";
                footerFont.Height = 11;
                footerFont.Weight = 400;
                footerFont.Italic = BOOL.False;
                footerFont.Underline = BOOL.False;
                footerFont.StrikeOut = BOOL.False;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to set footer font: {ex.Message}");
            return;
        }

        // Prepare output file name preserving the original extension
        string outputPath = "output" + extension;

        // Save the diagram using the appropriate format
        try
        {
            if (extension == ".vsdx")
            {
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            else if (extension == ".vdx")
            {
                diagram.Save(outputPath, SaveFileFormat.Vdx);
            }
            else
            {
                // Default to VSDX if the extension is unrecognized
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
            return;
        }

        Console.WriteLine($"Diagram saved successfully to {outputPath}");
    }
}