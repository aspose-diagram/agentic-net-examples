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

        try
        {
            // Load the diagram inside a using block as required.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page and one shape.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                Page page = diagram.Pages[0];
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Retrieve the first shape.
                Shape shape = page.Shapes[0];

                // Store original geometry (position) values for rollback.
                double originalPinX = shape.XForm.PinX.Value;
                double originalPinY = shape.XForm.PinY.Value;

                try
                {
                    // Begin a logical transaction: modify geometry.
                    shape.XForm.PinX.Value = originalPinX + 2.0; // Move shape right.
                    shape.XForm.PinY.Value = originalPinY + 1.0; // Move shape up.

                    // Simulate an error occurring after geometry changes.
                    throw new InvalidOperationException("Simulated exception during geometry update.");
                    
                    // If no exception, commit changes (nothing to do here).
                }
                catch (Exception ex)
                {
                    // Rollback geometry to original values.
                    shape.XForm.PinX.Value = originalPinX;
                    shape.XForm.PinY.Value = originalPinY;

                    // Refresh shape data to ensure consistency.
                    shape.RefreshData();

                    Console.Error.WriteLine($"Error occurred: {ex.Message}. Geometry changes have been rolled back.");
                }

                // Save the diagram after handling the transaction.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception e)
        {
            // Catch any unexpected errors from Aspose operations.
            Console.Error.WriteLine($"Unexpected error: {e.Message}");
        }
    }
}