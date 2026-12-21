using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define placeholder replacements
        var replacements = new Dictionary<string, string>
        {
            { "{Name}", "John Doe" },
            { "{Date}", DateTime.Today.ToShortDateString() }
        };

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Iterate through each text run within the shape
                    foreach (FormatTxt fmt in shape.Text.Value)
                    {
                        Txt txt = fmt as Txt;
                        if (txt != null && txt.Text != null)
                        {
                            // Apply each replacement to the text run
                            foreach (KeyValuePair<string, string> kvp in replacements)
                            {
                                if (txt.Text.Contains(kvp.Key))
                                {
                                    txt.Text = txt.Text.Replace(kvp.Key, kvp.Value);
                                }
                            }
                        }
                    }
                }
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}