using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        // Load diagrams concurrently using tasks
        try
        {
            Task<Diagram> loadTask1 = LoadDiagramAsync(inputPath);
            Task<Diagram> loadTask2 = LoadDiagramAsync(secondPath);
            Task.WaitAll(loadTask1, loadTask2);

            // Use using blocks to ensure proper disposal
            using (Diagram diagram1 = loadTask1.Result)
            using (Diagram diagram2 = loadTask2.Result)
            {
                try
                {
                    // Combine the second diagram into the first
                    diagram1.Combine(diagram2);

                    // Save the combined diagram
                    diagram1.Save(outputPath, SaveFileFormat.Vsdx);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error during combine or save: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagrams: {ex.Message}");
        }
    }

    // Asynchronously loads a diagram from the specified path
    static Task<Diagram> LoadDiagramAsync(string path)
    {
        return Task.Run(() =>
        {
            try
            {
                return new Diagram(path);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load diagram {path}: {ex.Message}");
                throw;
            }
        });
    }
}