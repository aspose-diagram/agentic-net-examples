using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block to ensure proper disposal.
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Example geometry modification: shift the first non-deleted shape on the first page.
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes.
                        if (shape.Del == BOOL.False)
                        {
                            // Move the shape by 0.5 units on both axes.
                            shape.XForm.PinX.Value += 0.5;
                            shape.XForm.PinY.Value += 0.5;
                            // Modification done; exit loops.
                            break;
                        }
                    }
                    // Only modify the first page.
                    break;
                }

                // Save the modified diagram back to the original file path.
                diagram.Save(inputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            }
        }
    }
}