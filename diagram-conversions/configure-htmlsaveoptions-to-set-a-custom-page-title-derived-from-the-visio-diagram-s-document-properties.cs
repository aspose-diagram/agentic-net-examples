using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.html";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the existing document title.
                string originalTitle = diagram.DocumentProps.Title;

                // Derive a custom title from the original title.
                string customTitle = $"Custom - {originalTitle}";

                // Set the custom title back to the document properties.
                diagram.DocumentProps.Title = customTitle;

                // Configure HTML save options.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Enable saving of the document title in the HTML output.
                htmlOptions.SaveTitle = true;

                // Save the diagram as HTML with the configured options.
                diagram.Save(outputPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}