using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape's width is locked
                        bool isWidthLocked = false;
                        if (shape.Protection != null && shape.Protection.LockWidth != null && shape.Protection.LockWidth.Value == BOOL.True)
                        {
                            isWidthLocked = true;
                        }

                        if (isWidthLocked)
                        {
                            // Log attempt to modify a locked element
                            Console.Error.WriteLine($"Attempted to modify locked shape (ID: {shape.ID}) - width is locked.");
                            continue;
                        }

                        try
                        {
                            // Modify the shape's width (example modification)
                            shape.XForm.Width.Value = 2.0;
                        }
                        catch (Exception ex)
                        {
                            // Log any unexpected errors during modification
                            Console.Error.WriteLine($"Error modifying shape ID {shape.ID}: {ex.Message}");
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur while loading or saving the diagram
            Console.Error.WriteLine($"Diagram processing failed: {ex.Message}");
        }
    }
}