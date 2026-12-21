using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Path to the custom TrueType font folder
        string fontFolder = "fonts";
        // Output Visio file
        string outputPath = "output.vsdx";

        // Verify the custom font folder exists
        if (!Directory.Exists(fontFolder))
        {
            Console.Error.WriteLine($"Font folder does not exist: {fontFolder}");
            return;
        }

        try
        {
            // Register the custom font folder for Aspose.Diagram rendering
            FontConfigs.SetFontFolder(fontFolder, true);

            // Create a new diagram instance
            using (Diagram diagram = new Diagram())
            {
                // Access the first page (created by default)
                Page page = diagram.Pages[0];

                // Define rectangle dimensions (in inches)
                double rectPinX = 2.0;
                double rectPinY = 2.0;
                double rectWidth = 4.0;
                double rectHeight = 2.0;

                // Draw a rectangle shape on the page
                long rectId = page.DrawRectangle(rectPinX, rectPinY, rectWidth, rectHeight);

                // Insert multiline text inside the rectangle bounds
                string multilineText = "First line\nSecond line\nThird line";
                Shape textShape = page.AddText(rectPinX, rectPinY, rectWidth, rectHeight, multilineText);

                // Apply custom TrueType font and 14‑point size to all characters in the text shape
                for (int i = 0; i < textShape.Chars.Count; i++)
                {
                    var ch = textShape.Chars[i];
                    ch.FontName.Value = "CustomFont";               // Replace with actual font name present in the folder
                    ch.Size.Value = 14.0 / 72.0;                    // Font size in inches (14 pt)
                }

                // Save the diagram to a VSDX file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}