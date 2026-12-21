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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Get the plain text of the shape
                    string shapeText = shape.Text.Value.Text;

                    // Skip shapes without text
                    if (string.IsNullOrEmpty(shapeText))
                        continue;

                    // Ensure the Chars collection matches the text length
                    // Iterate each character index
                    for (int i = 0; i < shapeText.Length && i < shape.Chars.Count; i++)
                    {
                        char c = shapeText[i];
                        // Check if the character is a vowel (case‑insensitive)
                        bool isVowel = "AEIOUaeiou".IndexOf(c) >= 0;
                        if (isVowel)
                        {
                            // Retrieve current style flags
                            StyleValue currentStyle = shape.Chars[i].Style.Value;
                            // Add underline flag while preserving other styles
                            shape.Chars[i].Style.Value = currentStyle | StyleValue.Underline;
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}