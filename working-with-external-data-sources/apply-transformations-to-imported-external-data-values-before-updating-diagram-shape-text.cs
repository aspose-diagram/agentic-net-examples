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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Refresh external data connections so shape data fields are populated
            diagram.Refresh();

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check if the shape has a data field (Data1) with a value
                    if (!string.IsNullOrWhiteSpace(shape.Data1))
                    {
                        // Apply a transformation to the imported data value (e.g., convert to upper case)
                        string transformedValue = shape.Data1.ToUpperInvariant();

                        // Update the shape's text with the transformed value
                        shape.Text.Value.Clear();
                        shape.Text.Value.Add(new Txt(transformedValue));

                        // Refresh shape data to synchronize changes
                        shape.RefreshData();
                    }
                }
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}