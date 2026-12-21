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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new stylesheet that defines underline style
                StyleSheet underlineStyle = new StyleSheet();
                underlineStyle.ID = diagram.StyleSheets.Count + 1;
                underlineStyle.Name = "UnderlineStyle";

                // Define character style with underline
                Aspose.Diagram.Char underlineChar = new Aspose.Diagram.Char();
                underlineChar.Style.Value = StyleValue.Underline;
                // Add the character style to the stylesheet
                underlineStyle.Chars.Add(underlineChar);

                // Add the stylesheet to the diagram
                diagram.StyleSheets.Add(underlineStyle);

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape contains any text
                        if (shape.Text != null && shape.Text.Value != null && shape.Text.Value.Count > 0)
                        {
                            // Apply the underline stylesheet to the shape's text
                            shape.TextStyle = underlineStyle;
                        }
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