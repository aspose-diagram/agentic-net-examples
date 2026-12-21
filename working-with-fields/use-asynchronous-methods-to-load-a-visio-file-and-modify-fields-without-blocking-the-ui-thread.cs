using System;
using System.IO;
using System.Threading.Tasks;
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

        try
        {
            // Load the diagram asynchronously to avoid blocking the thread.
            Diagram diagram = LoadDiagramAsync(inputPath).GetAwaiter().GetResult();

            // Modify custom shape properties (Props) in the diagram.
            ModifyShapeProperties(diagram);

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Asynchronously loads a Visio diagram from the specified path.
    private static async Task<Diagram> LoadDiagramAsync(string path)
    {
        return await Task.Run(() =>
        {
            try
            {
                // Synchronous constructor call wrapped in a background task.
                return new Diagram(path);
            }
            catch (Exception ex)
            {
                // Propagate any loading errors.
                throw new Exception($"Failed to load diagram: {ex.Message}", ex);
            }
        });
    }

    // Iterates through all pages and shapes, updating existing custom properties.
    private static void ModifyShapeProperties(Diagram diagram)
    {
        try
        {
            // Loop over each page in the diagram.
            for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
            {
                // Retrieve the current page.
                Page page = diagram.Pages[pageIndex];

                // Loop over each shape on the page.
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape has a Props collection before accessing it.
                    if (shape.Props != null && shape.Props.Count > 0)
                    {
                        // Iterate over each custom property.
                        foreach (Prop prop in shape.Props)
                        {
                            // Update the property's value.
                            prop.Value.Val = "Modified";
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Wrap any modification errors.
            throw new Exception($"Failed to modify shape properties: {ex.Message}", ex);
        }
    }
}