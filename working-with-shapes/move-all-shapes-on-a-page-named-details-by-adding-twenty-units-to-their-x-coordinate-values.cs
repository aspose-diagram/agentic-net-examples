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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Locate the page named "Details"
                Page? targetPage = null;
                foreach (Page page in diagram.Pages)
                {
                    if (page.Name == "Details")
                    {
                        targetPage = page;
                        break;
                    }
                }

                if (targetPage == null)
                {
                    Console.Error.WriteLine("Page named \"Details\" was not found.");
                    return;
                }

                // Move each non-deleted shape 20 units to the right (increase PinX)
                foreach (Shape shape in targetPage.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Add 20 to the X coordinate
                    shape.XForm.PinX.Value = shape.XForm.PinX.Value + 20;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}