using System;
using System.IO;
using System.Xml.Linq;
using System.Globalization;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // XML configuration file path
        string xmlPath = "config.xml";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {xmlPath}");
            return;
        }

        try
        {
            // Load the diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load XML configuration
                XDocument xdoc = XDocument.Load(xmlPath);
                XElement root = xdoc.Element("HeaderFooter");
                if (root == null)
                {
                    Console.Error.WriteLine("Invalid XML format: missing HeaderFooter root element.");
                    return;
                }

                // Apply header text
                XElement headerLeft = root.Element("HeaderLeft");
                if (headerLeft != null) diagram.HeaderFooter.HeaderLeft = headerLeft.Value;

                XElement headerCenter = root.Element("HeaderCenter");
                if (headerCenter != null) diagram.HeaderFooter.HeaderCenter = headerCenter.Value;

                XElement headerRight = root.Element("HeaderRight");
                if (headerRight != null) diagram.HeaderFooter.HeaderRight = headerRight.Value;

                // Apply footer text
                XElement footerLeft = root.Element("FooterLeft");
                if (footerLeft != null) diagram.HeaderFooter.FooterLeft = footerLeft.Value;

                XElement footerCenter = root.Element("FooterCenter");
                if (footerCenter != null) diagram.HeaderFooter.FooterCenter = footerCenter.Value;

                XElement footerRight = root.Element("FooterRight");
                if (footerRight != null) diagram.HeaderFooter.FooterRight = footerRight.Value;

                // Apply margins
                XElement headerMarginElem = root.Element("HeaderMargin");
                if (headerMarginElem != null && double.TryParse(headerMarginElem.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double headerMargin))
                {
                    diagram.HeaderFooter.HeaderMargin.Value = headerMargin;
                }

                XElement footerMarginElem = root.Element("FooterMargin");
                if (footerMarginElem != null && double.TryParse(footerMarginElem.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double footerMargin))
                {
                    diagram.HeaderFooter.FooterMargin.Value = footerMargin;
                }

                // Apply font settings
                XElement fontElem = root.Element("Font");
                if (fontElem != null)
                {
                    HeaderFooterFont font = diagram.HeaderFooter.HeaderFooterFont;

                    XElement faceNameElem = fontElem.Element("FaceName");
                    if (faceNameElem != null) font.FaceName = faceNameElem.Value;

                    XElement heightElem = fontElem.Element("Height");
                    if (heightElem != null && int.TryParse(heightElem.Value, out int height))
                    {
                        font.Height = height;
                    }

                    XElement weightElem = fontElem.Element("Weight");
                    if (weightElem != null && int.TryParse(weightElem.Value, out int weight))
                    {
                        font.Weight = weight;
                    }

                    XElement italicElem = fontElem.Element("Italic");
                    if (italicElem != null && bool.TryParse(italicElem.Value, out bool italic))
                    {
                        font.Italic = italic ? BOOL.True : BOOL.False;
                    }

                    XElement underlineElem = fontElem.Element("Underline");
                    if (underlineElem != null && bool.TryParse(underlineElem.Value, out bool underline))
                    {
                        font.Underline = underline ? BOOL.True : BOOL.False;
                    }

                    XElement strikeOutElem = fontElem.Element("StrikeOut");
                    if (strikeOutElem != null && bool.TryParse(strikeOutElem.Value, out bool strikeOut))
                    {
                        font.StrikeOut = strikeOut ? BOOL.True : BOOL.False;
                    }
                }

                // Apply color if specified (hex format #RRGGBB)
                XElement colorElem = root.Element("Color");
                if (colorElem != null)
                {
                    string hex = colorElem.Value.TrimStart('#');
                    if (hex.Length == 6 &&
                        int.TryParse(hex.Substring(0, 2), NumberStyles.HexNumber, null, out int r) &&
                        int.TryParse(hex.Substring(2, 2), NumberStyles.HexNumber, null, out int g) &&
                        int.TryParse(hex.Substring(4, 2), NumberStyles.HexNumber, null, out int b))
                    {
                        diagram.HeaderFooter.HeaderFooterColor = Color.FromArgb(r, g, b);
                    }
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