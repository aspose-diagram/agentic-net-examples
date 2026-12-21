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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the current page
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Store original ID and name
                    long originalId = shape.ID;
                    string originalName = shape.NameU;

                    // Rename the shape by appending a suffix
                    string newName = originalName + "_Renamed";
                    shape.NameU = newName;

                    // Verify that the shape ID has not changed after renaming
                    if (shape.ID != originalId)
                    {
                        throw new Exception($"Shape ID changed after renaming. Original ID: {originalId}, Current ID: {shape.ID}");
                    }
                }
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}