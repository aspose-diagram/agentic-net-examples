using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Prepare header and footer settings.
        var settings = new HeaderSettings
        {
            HeaderLeft = "Company Confidential",
            HeaderCenter = "Report Title",
            HeaderRight = "Date: &d",
            FooterLeft = "Prepared by: John Doe",
            FooterCenter = "",
            FooterRight = "Page: &p of &P",
            HeaderMargin = 0.5,   // inches
            FooterMargin = 0.5,   // inches
            FontFaceName = "Arial",
            FontHeight = 12,      // points (int)
            FontWeight = 700,     // 700 = bold
            FontItalic = BOOL.False,
            FontUnderline = BOOL.False,
            FontStrikeOut = BOOL.False,
            FontColor = Color.Black
        };

        // Apply the settings and save the diagram.
        ApplyHeadersAndSave(inputPath, outputPath, settings);
    }

    /// <summary>
    /// Loads a Visio diagram, applies header/footer settings, and saves it to the specified output path.
    /// </summary>
    /// <param name="inputPath">Path to the source diagram file.</param>
    /// <param name="outputPath">Path where the modified diagram will be saved.</param>
    /// <param name="settings">Header and footer configuration.</param>
    static void ApplyHeadersAndSave(string inputPath, string outputPath, HeaderSettings settings)
    {
        try
        {
            // Load the diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Apply header text.
                diagram.HeaderFooter.HeaderLeft = settings.HeaderLeft;
                diagram.HeaderFooter.HeaderCenter = settings.HeaderCenter;
                diagram.HeaderFooter.HeaderRight = settings.HeaderRight;

                // Apply footer text.
                diagram.HeaderFooter.FooterLeft = settings.FooterLeft;
                diagram.HeaderFooter.FooterCenter = settings.FooterCenter;
                diagram.HeaderFooter.FooterRight = settings.FooterRight;

                // Apply margins (in inches).
                diagram.HeaderFooter.HeaderMargin.Value = settings.HeaderMargin;
                diagram.HeaderFooter.FooterMargin.Value = settings.FooterMargin;

                // Configure font properties for header/footer.
                var font = diagram.HeaderFooter.HeaderFooterFont;
                font.FaceName = settings.FontFaceName;
                font.Height = settings.FontHeight;
                font.Weight = settings.FontWeight;
                font.Italic = settings.FontItalic;
                font.Underline = settings.FontUnderline;
                font.StrikeOut = settings.FontStrikeOut;

                // Set the color of the header/footer text.
                diagram.HeaderFooter.HeaderFooterColor = settings.FontColor;

                // Save the modified diagram to the output path in VSDX format.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}

/// <summary>
/// Represents header and footer configuration for a Visio diagram.
/// </summary>
class HeaderSettings
{
    public string HeaderLeft { get; set; } = "";
    public string HeaderCenter { get; set; } = "";
    public string HeaderRight { get; set; } = "";
    public string FooterLeft { get; set; } = "";
    public string FooterCenter { get; set; } = "";
    public string FooterRight { get; set; } = "";
    public double HeaderMargin { get; set; } = 0.0;
    public double FooterMargin { get; set; } = 0.0;
    public string FontFaceName { get; set; } = "";
    public int FontHeight { get; set; } = 0;
    public int FontWeight { get; set; } = 400; // Normal weight
    public BOOL FontItalic { get; set; } = BOOL.False;
    public BOOL FontUnderline { get; set; } = BOOL.False;
    public BOOL FontStrikeOut { get; set; } = BOOL.False;
    public Color FontColor { get; set; } = Color.Black;
}