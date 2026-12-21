using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Output merged diagram and thumbnail image
        string outputPath = "merged.vsdx";
        string thumbnailPath = "thumbnail.png";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the first diagram
            Diagram diagram = new Diagram(inputPath);

            // Load the second diagram to be merged
            Diagram diagramToMerge = new Diagram(secondPath);

            // Merge the second diagram into the first one
            diagram.Combine(diagramToMerge);

            // Save the merged diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram merging: {ex.Message}");
            return;
        }

        try
        {
            // Load the merged diagram (could reuse the existing instance, but reloading ensures saved state)
            Diagram mergedDiagram = new Diagram(outputPath);

            // Configure image save options for PNG thumbnail of the first page
            ImageSaveOptions imageOptions = new ImageSaveOptions(SaveFileFormat.Png);
            imageOptions.PageIndex = 0;      // First page (zero‑based)
            imageOptions.PageCount = 1;      // Export only one page
            imageOptions.Scale = 0.2f;       // Reduce size to create a thumbnail

            // Save the thumbnail image
            mergedDiagram.Save(thumbnailPath, imageOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error generating thumbnail: {ex.Message}");
        }
    }
}