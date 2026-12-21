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
                // Iterate through each page
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        bool shapeModified = false;

                        // Iterate through each text run in the shape
                        foreach (FormatTxt fmt in shape.Text.Value)
                        {
                            // Cast to Txt to access the Text property
                            Txt txt = fmt as Txt;
                            if (txt != null && txt.Text != null && txt.Text.Contains("TODO"))
                            {
                                // Replace all occurrences of 'TODO' with an empty string
                                txt.Text = txt.Text.Replace("TODO", string.Empty);
                                shapeModified = true;
                            }
                        }

                        // Log the shape ID if any replacement occurred
                        if (shapeModified)
                        {
                            Console.WriteLine($"Modified shape ID: {shape.ID}");
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}