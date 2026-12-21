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

            bool flagSet = false;

            // Iterate through pages and shapes to find a rotated shape
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check if the shape has a non‑zero rotation angle
                    if (shape.XForm.Angle.Value != 0)
                    {
                        // Ensure the ThreeDFormat object is available
                        if (shape.ThreeDFormat != null)
                        {
                            // Set KeepTextFlat to true to keep text horizontal
                            shape.ThreeDFormat.KeepTextFlat.Value = BOOL.True;
                            Console.WriteLine($"KeepTextFlat set to true on shape ID {shape.ID} (Page ID {page.ID}).");
                            flagSet = true;
                        }
                        // Exit after setting the flag on the first rotated shape
                        break;
                    }
                }

                if (flagSet)
                    break;
            }

            if (!flagSet)
            {
                Console.WriteLine("No rotated shape found in the diagram.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}