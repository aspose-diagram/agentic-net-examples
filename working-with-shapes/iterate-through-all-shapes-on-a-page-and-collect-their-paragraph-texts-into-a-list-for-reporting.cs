using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // List to hold all paragraph texts from shapes
        List<string> paragraphTexts = new List<string>();

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages.");
                    return;
                }

                // Work with the first page (index 0)
                Page page = diagram.Pages[0];

                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Iterate through the text fragments (FormatTxt collection) of the shape
                    for (int i = 0; i < shape.Text.Value.Count; i++)
                    {
                        FormatTxt fmt = shape.Text.Value[i];
                        Txt txt = fmt as Txt;
                        if (txt != null)
                        {
                            // Add the text of the paragraph to the list
                            paragraphTexts.Add(txt.Text);
                        }
                    }
                }
            }

            // Reporting: output the collected paragraph texts
            Console.WriteLine("Collected Paragraph Texts:");
            foreach (string text in paragraphTexts)
            {
                Console.WriteLine(text);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}