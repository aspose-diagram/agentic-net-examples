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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Check if the diagram contains hidden information
            bool hasHiddenInfo = diagram.HasHiddenInfo();

            // Record original file size for later comparison
            long originalSize = new FileInfo(inputPath).Length;

            // Combine flags to remove all supported hidden information
            int removeFlags = (int)(
                RemoveHiddenInfoItem.PersonalInfo |
                RemoveHiddenInfoItem.Shapes |
                RemoveHiddenInfoItem.Masters |
                RemoveHiddenInfoItem.Styles |
                RemoveHiddenInfoItem.DataRecordSets);

            // Remove hidden information based on the combined flags
            diagram.RemoveHiddenInformation(removeFlags);

            // Remove any VBA project data if present
            diagram.VbProjectData = null;

            // Save the cleaned diagram to the output file in VSDX format
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            // Record cleaned file size
            long cleanedSize = new FileInfo(outputPath).Length;

            // Log results
            Console.WriteLine($"Hidden information present before removal: {hasHiddenInfo}");
            Console.WriteLine($"Original file size: {originalSize} bytes");
            Console.WriteLine($"Cleaned file size: {cleanedSize} bytes");
            Console.WriteLine($"Data removed: {originalSize - cleanedSize} bytes");
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}