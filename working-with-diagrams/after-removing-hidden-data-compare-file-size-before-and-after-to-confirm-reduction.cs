using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Record original file size
                long originalSize = new FileInfo(inputPath).Length;

                // Determine if hidden information is present
                bool hasHidden = diagram.HasHiddenInfo();

                // Remove hidden information if it exists
                if (hasHidden)
                {
                    // Combine flags to remove hidden shapes and masters
                    int flags = (int)(RemoveHiddenInfoItem.Shapes | RemoveHiddenInfoItem.Masters);
                    diagram.RemoveHiddenInformation(flags);
                }

                // Save the cleaned diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                // Record new file size
                long newSize = new FileInfo(outputPath).Length;

                // Compare sizes and report the result
                if (newSize < originalSize)
                {
                    Console.WriteLine($"Hidden data removed. Size reduced from {originalSize} bytes to {newSize} bytes.");
                }
                else if (newSize == originalSize)
                {
                    Console.WriteLine($"No size change detected. File size remains {originalSize} bytes.");
                }
                else
                {
                    Console.WriteLine($"File size increased after processing (original: {originalSize} bytes, new: {newSize} bytes).");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}