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
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new stylesheet for title shapes
                StyleSheet titleStyle = new StyleSheet();
                titleStyle.ID = diagram.StyleSheets.Count + 1;
                titleStyle.Name = "TitleStyle";

                // Define character formatting: font name and size
                Aspose.Diagram.Char titleChar = new Aspose.Diagram.Char();
                titleChar.FontName.Value = "Arial";
                titleChar.Size.Value = 14; // Font size

                // Add the character definition to the stylesheet
                titleStyle.Chars.Add(titleChar);

                // Add the stylesheet to the diagram's collection
                diagram.StyleSheets.Add(titleStyle);

                // Iterate through all pages and shapes to apply the stylesheet to title shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify title shapes by NameU containing "Title" (case-insensitive)
                        if (!string.IsNullOrEmpty(shape.NameU) &&
                            shape.NameU.IndexOf("Title", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Apply the custom stylesheet to the shape's text style
                            shape.TextStyle = titleStyle;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}