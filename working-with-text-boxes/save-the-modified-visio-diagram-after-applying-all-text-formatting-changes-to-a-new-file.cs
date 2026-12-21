using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Check if the shape contains any text
                        if (shape.Text != null && shape.Text.Value != null && shape.Text.Value.Count > 0)
                        {
                            // Ensure there is at least one character run to format
                            for (int i = 0; i < shape.Chars.Count; i++)
                            {
                                // Set the font name for the character run
                                shape.Chars[i].FontName.Value = "Arial";

                                // Set the font size (points). Convert points to inches (1 point = 1/72 inch)
                                shape.Chars[i].Size.Value = 12.0 / 72.0;

                                // Apply bold style using the StyleValue enum
                                shape.Chars[i].Style.Value = StyleValue.Bold;

                                // Set the font color to black using a hex string
                                shape.Chars[i].Color.Value = "#000000";
                            }
                        }
                    }
                }

                // Save the modified diagram to a new file in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}