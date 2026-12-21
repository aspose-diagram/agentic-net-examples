using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output image file (PNG format)
        string outputPath = "output.png";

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
                // Aspose.Diagram does not provide a per‑comment visibility property.
                // To hide all comment overlays during rendering, configure the save options below.
                // (The loop over annotations is retained for possible future processing but does not modify visibility.)
                foreach (Page page in diagram.Pages)
                {
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // No visibility flag to set on Annotation; placeholder for other annotation processing if needed.
                        // Example: you could modify the comment text via annotation.Comment.Value = "New text";
                    }
                }

                // Configure image save options to hide comment overlays during rendering
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                saveOptions.IsExportComments = false; // Hide comments

                // Save the diagram as an image without comments
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
