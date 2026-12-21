using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Desired output path (DOCX format)
        string outputPath = "output.docx";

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
                // Iterate over all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate over all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Set the font for every character run in the shape
                        for (int charIdx = 0; charIdx < shape.Chars.Count; charIdx++)
                        {
                            shape.Chars[charIdx].FontName.Value = "Arial";
                        }

                        // Set line spacing for every paragraph in the shape
                        for (int paraIdx = 0; paraIdx < shape.Paras.Count; paraIdx++)
                        {
                            // SpLine is the line spacing value (in lines)
                            shape.Paras[paraIdx].SpLine.Value = 1.5;
                        }
                    }
                }

                // TODO: Save the diagram as DOCX when the appropriate SaveFileFormat is available.
                // Example (if supported):
                // diagram.Save(outputPath, SaveFileFormat.Docx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}