using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram path (fallback to default if not provided)
        string inputPath = args.Length > 0 ? args[0] : "input.vsdx";
        // Output diagram path (fallback to default if not provided)
        string outputPath = args.Length > 1 ? args[1] : "output.vsdx";
        // Desired new width (in inches)
        double newWidth = args.Length > 2 && double.TryParse(args[2], out double w) ? w : 2.0;
        // Desired new height (in inches)
        double newHeight = args.Length > 3 && double.TryParse(args[3], out double h) ? h : 1.0;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Modify shape dimensions
                        shape.XForm.Width.Value = newWidth;
                        shape.XForm.Height.Value = newHeight;

                        // Output status message for the modified shape
                        Console.WriteLine($"Modified shape ID {shape.ID} on page {page.ID}: Width={newWidth}, Height={newHeight}");
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}