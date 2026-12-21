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

        // Output image files (exported with synchronized comment visibility)
        string outputPath = "output1.png";
        string outputSecondPath = "output2.png";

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
            // Define export options with comment visibility enabled
            ImageSaveOptions exportOptions = new ImageSaveOptions(SaveFileFormat.Png);
            exportOptions.IsExportComments = true; // Ensure comments are exported

            // Process the first diagram
            using (Diagram diagram1 = new Diagram(inputPath))
            {
                // Save the diagram as an image using the shared export options
                diagram1.Save(outputPath, exportOptions);
            }

            // Process the second diagram
            using (Diagram diagram2 = new Diagram(secondPath))
            {
                // Save the diagram as an image using the same export options
                diagram2.Save(outputSecondPath, exportOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}