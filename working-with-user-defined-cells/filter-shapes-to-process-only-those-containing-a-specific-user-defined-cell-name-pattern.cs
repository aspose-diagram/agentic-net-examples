using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the user-defined cell name pattern to filter shapes.
        string cellNamePattern = "Custom";

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes.
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Check each user-defined cell in the shape.
                    foreach (User user in shape.Users)
                    {
                        // If the cell name contains the pattern (case‑insensitive), process the shape.
                        if (!string.IsNullOrEmpty(user.Name) &&
                            user.Name.IndexOf(cellNamePattern, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Example processing: append a suffix to the cell value.
                            string originalValue = user.Value?.Val ?? string.Empty;
                            user.Value.Val = originalValue + "_processed";

                            // Output information about the processed shape.
                            Console.WriteLine($"Shape ID {shape.ID} on page {page.ID} has user cell '{user.Name}' with new value '{user.Value.Val}'.");
                            
                            // Break after processing the first matching user cell for this shape (optional).
                            break;
                        }
                    }
                }
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}