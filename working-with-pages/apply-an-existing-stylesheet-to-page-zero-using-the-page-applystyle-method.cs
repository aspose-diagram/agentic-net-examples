using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output Visio file after applying the stylesheet.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the document contains at least one stylesheet.
                if (diagram.StyleSheets.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any stylesheets.");
                    return;
                }

                // Retrieve the first stylesheet (existing stylesheet to apply).
                StyleSheet existingStyle = diagram.StyleSheets[0];
                int styleId = existingStyle.ID;

                // Get the first page (page zero).
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages.");
                    return;
                }

                Page pageZero = diagram.Pages[0];

                // Apply the existing stylesheet to page zero.
                // ApplyStyle takes line style ID, fill style ID, and text style ID.
                pageZero.ApplyStyle(styleId, styleId, styleId);

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}