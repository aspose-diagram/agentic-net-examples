using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram inside a using block (mandatory pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram contains no pages.");
                    return;
                }

                // Create a custom stylesheet (ID must be unique)
                StyleSheet customStyle = new StyleSheet();
                customStyle.ID = diagram.StyleSheets.Count + 1;
                customStyle.Name = "CustomParagraphSpacing";

                // Example: add a character style to the stylesheet (optional)
                Aspose.Diagram.Char styleChar = new Aspose.Diagram.Char();
                styleChar.IX = 0;
                styleChar.Color.Value = "#0000FF"; // blue text
                customStyle.Chars.Add(styleChar);

                // Add the stylesheet to the document
                diagram.StyleSheets.Add(customStyle);

                // Apply the stylesheet to the first page (Char, Line, Fill IDs are the same)
                diagram.Pages[0].ApplyStyle(customStyle.ID, customStyle.ID, customStyle.ID);

                // Insert a text shape on the first page
                Page firstPage = diagram.Pages[0];
                Shape textShape = firstPage.AddText(2.0, 2.0, 3.0, 1.0, "First paragraph.\nSecond paragraph.");

                // Desired paragraph line spacing (in lines)
                double desiredSpacing = 2.0; // 2 lines

                // Apply paragraph spacing to all paragraphs of the text shape
                for (int i = 0; i < textShape.Paras.Count; i++)
                {
                    // Set the line spacing value
                    textShape.Paras[i].SpLine.Value = desiredSpacing;
                }

                // Verify that the spacing was applied correctly
                bool allMatch = true;
                for (int i = 0; i < textShape.Paras.Count; i++)
                {
                    double actual = textShape.Paras[i].SpLine.Value;
                    if (Math.Abs(actual - desiredSpacing) > 0.0001)
                    {
                        allMatch = false;
                        Console.Error.WriteLine($"Paragraph {i} spacing mismatch. Expected: {desiredSpacing}, Actual: {actual}");
                    }
                }

                if (!allMatch)
                {
                    throw new Exception("Paragraph spacing verification failed.");
                }
                else
                {
                    Console.WriteLine("Paragraph spacing applied and verified successfully.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}