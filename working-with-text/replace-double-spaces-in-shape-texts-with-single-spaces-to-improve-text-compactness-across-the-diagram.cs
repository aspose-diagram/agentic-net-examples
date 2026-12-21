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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Get the current plain text of the shape
                    string currentText = shape.Text.Value.Text;

                    // Skip shapes without text
                    if (string.IsNullOrEmpty(currentText))
                        continue;

                    // Replace double (or multiple) spaces with a single space
                    string updatedText = currentText;
                    while (updatedText.Contains("  "))
                    {
                        updatedText = updatedText.Replace("  ", " ");
                    }

                    // If the text was changed, update the shape's text
                    if (updatedText != currentText)
                    {
                        // Clear existing text runs
                        shape.Text.Value.Clear();

                        // Add the new text as a single Txt run
                        shape.Text.Value.Add(new Txt(updatedText));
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