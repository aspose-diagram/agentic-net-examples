using System;
using System.IO;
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

        try
        {
            // Load the diagram from the input file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Counters for locked properties
                int lockedWidthCount = 0;
                int lockedHeightCount = 0;
                int lockedRotationCount = 0;

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];
                        // Ensure the Protection object is available
                        if (shape.Protection != null)
                        {
                            // Check if width is locked
                            if (shape.Protection.LockWidth != null && shape.Protection.LockWidth.Value == BOOL.True)
                                lockedWidthCount++;

                            // Check if height is locked
                            if (shape.Protection.LockHeight != null && shape.Protection.LockHeight.Value == BOOL.True)
                                lockedHeightCount++;

                            // Check if rotation is locked
                            if (shape.Protection.LockRotate != null && shape.Protection.LockRotate.Value == BOOL.True)
                                lockedRotationCount++;
                        }
                    }
                }

                // Create JSON summary
                string json = $"{{\"lockedWidth\":{lockedWidthCount},\"lockedHeight\":{lockedHeightCount},\"lockedRotation\":{lockedRotationCount}}}";

                // Output the JSON to the console
                Console.WriteLine(json);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}