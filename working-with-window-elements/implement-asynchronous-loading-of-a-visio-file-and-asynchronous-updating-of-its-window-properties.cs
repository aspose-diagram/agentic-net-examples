using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram asynchronously.
            Diagram diagram = LoadDiagramAsync(inputPath).GetAwaiter().GetResult();

            // Update window properties asynchronously.
            UpdateWindowPropertiesAsync(diagram).GetAwaiter().GetResult();

            // Save the modified diagram asynchronously.
            SaveDiagramAsync(diagram, outputPath).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    // Asynchronously loads a Visio diagram from the specified path.
    private static async Task<Diagram> LoadDiagramAsync(string path)
    {
        return await Task.Run(() =>
        {
            try
            {
                // Load the diagram using the Aspose.Diagram constructor.
                return new Diagram(path);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
                throw;
            }
        });
    }

    // Asynchronously updates window properties of the diagram.
    private static async Task UpdateWindowPropertiesAsync(Diagram diagram)
    {
        await Task.Run(() =>
        {
            try
            {
                // Ensure there is at least one window to modify.
                if (diagram.Windows.Count == 0)
                {
                    Console.Error.WriteLine("Diagram contains no windows to update.");
                    return;
                }

                // Retrieve the first window.
                Window window = diagram.Windows[0];

                // Update visibility and grid settings using BOOL values.
                window.ShowGrid = BOOL.True;
                window.ShowGuides = BOOL.True;
                window.ShowRulers = BOOL.True;
                window.ShowPageBreaks = BOOL.True;
                window.DynamicGridEnabled = BOOL.True;
                window.ShowConnectionPoints = BOOL.True;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to update window properties: {ex.Message}");
                throw;
            }
        });
    }

    // Asynchronously saves the diagram to the specified output path.
    private static async Task SaveDiagramAsync(Diagram diagram, string outputPath)
    {
        await Task.Run(() =>
        {
            try
            {
                // Save the diagram in VSDX format.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
                throw;
            }
        });
    }
}