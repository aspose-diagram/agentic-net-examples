using System;
using System.IO;
using System.Diagnostics;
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
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Start measuring the batch field update execution time.
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            // Iterate through all pages.
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page.
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes.
                    if (shape.Del == BOOL.True)
                        continue;

                    // Proceed only if the shape contains at least one field.
                    if (shape.Fields != null && shape.Fields.Count > 0)
                    {
                        // Update each field in the shape.
                        for (int i = 0; i < shape.Fields.Count; i++)
                        {
                            Field field = shape.Fields[i];
                            // Set a new value for the field.
                            field.Value.Val = "Updated";
                            // Reset unit and formula to undefined/empty.
                            field.Value.Ufev.Unit = MeasureConst.Undefined;
                            field.Value.Ufev.F = "";
                        }
                    }
                }
            }

            // Stop the timer after all updates are done.
            stopwatch.Stop();

            // Output the elapsed time.
            Console.WriteLine($"Batch field update elapsed time: {stopwatch.Elapsed}");

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}