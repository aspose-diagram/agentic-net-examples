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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Desired font size for numeric characters (in inches; 24 points = 24/72 inches)
            double numericFontSizeInches = 24.0 / 72.0;

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape contains text
                    if (shape.Text == null || shape.Text.Value == null)
                        continue;

                    string fullText = shape.Text.Value.Text;
                    if (string.IsNullOrEmpty(fullText))
                        continue;

                    // Iterate over characters; use the smaller of text length and Char collection count
                    int charCount = Math.Min(fullText.Length, shape.Chars.Count);
                    for (int i = 0; i < charCount; i++)
                    {
                        char c = fullText[i];
                        // If the character is a digit, change its font size
                        if (char.IsDigit(c))
                        {
                            shape.Chars[i].Size.Value = numericFontSizeInches;
                        }
                        // Non‑numeric characters are left unchanged
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}