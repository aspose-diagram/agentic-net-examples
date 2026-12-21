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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Enable protection for position, size, and rotation
                    shape.Protection.LockMoveX.Value = BOOL.True;   // Lock X‑position
                    shape.Protection.LockMoveY.Value = BOOL.True;   // Lock Y‑position
                    shape.Protection.LockWidth.Value = BOOL.True;   // Lock width
                    shape.Protection.LockHeight.Value = BOOL.True;  // Lock height
                    shape.Protection.LockRotate.Value = BOOL.True;  // Lock rotation
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved with shape protection to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}