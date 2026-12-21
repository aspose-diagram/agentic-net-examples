using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output image file
        string outputPath = "output.png";
        // Font name to which the shadow effect will be applied
        string targetFont = "Arial";

        // Verify input file exists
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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape contains text
                        if (shape.Text == null || string.IsNullOrEmpty(shape.Text.Value.Text))
                            continue;

                        bool fontMatchFound = false;

                        // Iterate through character runs to find the target font
                        for (int i = 0; i < shape.Chars.Count; i++)
                        {
                            // Font index stored in the character cell
                            int fontIdx = shape.Chars[i].Font.Value;

                            // Validate font index range
                            if (fontIdx >= 0 && fontIdx < diagram.Fonts.Count)
                            {
                                Font font = diagram.Fonts[fontIdx];
                                if (font.Name.Equals(targetFont, StringComparison.OrdinalIgnoreCase))
                                {
                                    fontMatchFound = true;
                                    break;
                                }
                            }
                        }

                        // Apply shadow effect only if the target font is used in the shape
                        if (fontMatchFound)
                        {
                            // Set simple drop shadow type
                            shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;
                            // Shadow color (black)
                            shape.Fill.ShdwForegnd.Value = "#000000";
                            // Shadow transparency (30%)
                            shape.Fill.ShdwForegndTrans.Value = 0.3;
                            // Shadow offset values (adjust as needed)
                            shape.Fill.ShapeShdwOffsetX.Value = 0.05;
                            shape.Fill.ShapeShdwOffsetY.Value = 0.05;
                        }
                    }
                }

                // Save the modified diagram as a PNG image
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}