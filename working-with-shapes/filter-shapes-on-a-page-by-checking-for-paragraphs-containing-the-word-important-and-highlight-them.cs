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

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    bool containsImportant = false;

                    // Check each text element (treated as a paragraph) for the keyword "Important"
                    for (int i = 0; i < shape.Text.Value.Count; i++)
                    {
                        Txt txt = shape.Text.Value[i] as Txt;
                        if (txt != null && txt.Text != null && txt.Text.Contains("Important"))
                        {
                            containsImportant = true;
                            break;
                        }
                    }

                    // Highlight shapes that contain the keyword
                    if (containsImportant)
                    {
                        // Set line color to yellow and increase line weight for highlighting
                        shape.Line.LineColor.Value = "#FFFF00";
                        shape.Line.LineWeight.Value = 2.0;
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