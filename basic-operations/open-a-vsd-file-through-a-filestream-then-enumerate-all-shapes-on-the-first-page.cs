using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (VSD format)
        string inputPath = "input.vsd";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Open the VSD file via a FileStream
            using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Load the diagram from the stream
                using (Diagram diagram = new Diagram(fs))
                {
                    // Ensure the diagram contains at least one page
                    if (diagram.Pages.Count == 0)
                    {
                        Console.WriteLine("The diagram contains no pages.");
                        return;
                    }

                    // Get the first page
                    Page firstPage = diagram.Pages[0];

                    // Enumerate all shapes on the first page
                    foreach (Shape shape in firstPage.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Output basic shape information
                        Console.WriteLine($"Shape ID: {shape.ID}, Name: {shape.NameU}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}