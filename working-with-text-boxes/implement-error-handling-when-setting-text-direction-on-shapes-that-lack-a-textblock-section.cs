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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    try
                    {
                        // Attempt to set the text direction to vertical
                        shape.TextBlock.TextDirection.Value = TextDirectionValue.Vertical;
                    }
                    catch (Exception ex)
                    {
                        // Handle shapes that do not have a TextBlock section
                        Console.Error.WriteLine($"Shape ID {shape.ID} on page '{page.Name}' does not have a TextBlock section: {ex.Message}");
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // General error handling for Aspose operations
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}