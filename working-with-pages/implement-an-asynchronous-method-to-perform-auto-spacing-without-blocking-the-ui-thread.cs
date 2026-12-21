using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Perform auto-spacing asynchronously without blocking the UI thread.
            AutoSpaceAsync(diagram).GetAwaiter().GetResult();

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Asynchronously auto-spaces all shapes on each page of the diagram.
    /// </summary>
    /// <param name="diagram">The diagram to process.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task AutoSpaceAsync(Diagram diagram)
    {
        try
        {
            // Iterate over each page and apply auto-spacing on a background thread.
            foreach (Page page in diagram.Pages)
            {
                await Task.Run(() =>
                {
                    // Configure auto-space options (horizontal and vertical distances).
                    AutoSpaceOptions options = new AutoSpaceOptions();
                    options.DistanceInHorizontal = 2;
                    options.DistanceInVertical = 2;

                    // Apply auto-spacing to all shapes on the current page.
                    page.AutoSpaceShapes(page.Shapes, options);
                });
            }
        }
        catch (Exception ex)
        {
            // Propagate any exceptions to the caller.
            Console.Error.WriteLine($"Auto-spacing failed: {ex.Message}");
            throw;
        }
    }
}