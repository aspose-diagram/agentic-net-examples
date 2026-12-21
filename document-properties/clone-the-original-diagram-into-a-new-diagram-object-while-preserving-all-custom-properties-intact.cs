using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output cloned Visio file path
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the original diagram inside a using block
            using (Diagram originalDiagram = new Diagram(inputPath))
            {
                // Save the original diagram to a memory stream in VSDX format
                using (MemoryStream ms = new MemoryStream())
                {
                    originalDiagram.Save(ms, SaveFileFormat.Vsdx);
                    ms.Position = 0; // Reset stream position for reading

                    // Load a new diagram from the memory stream (clone)
                    using (Diagram clonedDiagram = new Diagram(ms))
                    {
                        // Save the cloned diagram to the output file
                        clonedDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                    }
                }
            }

            Console.WriteLine($"Diagram cloned successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during cloning: {ex.Message}");
        }
    }
}