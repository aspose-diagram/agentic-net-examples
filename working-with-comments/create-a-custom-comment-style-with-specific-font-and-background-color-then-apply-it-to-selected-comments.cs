using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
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
                // ------------------------------------------------------------
                // Create a custom style sheet for comments (font + background)
                // ------------------------------------------------------------
                StyleSheet commentStyle = new StyleSheet();
                commentStyle.ID = diagram.StyleSheets.Count + 1;

                // Configure character formatting: Arial font, white text
                Aspose.Diagram.Char charFormat = new Aspose.Diagram.Char();
                charFormat.IX = 0; // first character run
                charFormat.FontName.Value = "Arial";
                charFormat.Color.Value = "#FFFFFF"; // white font color
                commentStyle.Chars.Add(charFormat);

                // Configure fill formatting: red background, solid fill
                commentStyle.Fill.FillForegnd.Value = "#FF0000"; // red background
                commentStyle.Fill.FillPattern.Value = 1; // solid fill

                // Add the style sheet to the diagram
                diagram.StyleSheets.Add(commentStyle);

                // ------------------------------------------------------------
                // Iterate through pages and apply the style to selected comments
                // ------------------------------------------------------------
                foreach (Page page in diagram.Pages)
                {
                    // Collect annotations that contain the word "apply"
                    var selectedAnnotations = new System.Collections.Generic.List<Annotation>();
                    foreach (Annotation ann in page.PageSheet.Annotations)
                    {
                        if (ann.Comment != null && ann.Comment.Value != null && ann.Comment.Value.Contains("apply"))
                        {
                            selectedAnnotations.Add(ann);
                        }
                    }

                    // Create a shape for each selected comment and apply the style
                    for (int i = 0; i < selectedAnnotations.Count; i++)
                    {
                        Annotation ann = selectedAnnotations[i];

                        // Position the shape (simple layout: staggered horizontally)
                        double pinX = 1.0 + i * 3.0;
                        double pinY = 1.0;
                        double width = 2.5;
                        double height = 1.0;

                        // Add a rectangle shape at the calculated position
                        long shapeId = page.DrawRectangle(pinX, pinY, width, height);
                        Shape shape = page.Shapes.GetShape(shapeId);

                        // Clear any existing text and add the comment text
                        shape.Text.Value.Clear();
                        shape.Text.Value.Add(new Txt(ann.Comment.Value));

                        // Apply the custom style sheet to the shape's text and fill
                        shape.TextStyle = commentStyle;
                        shape.FillStyle = commentStyle;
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