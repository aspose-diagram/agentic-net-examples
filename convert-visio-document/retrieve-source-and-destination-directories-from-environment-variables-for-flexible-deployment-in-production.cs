using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Retrieve source and destination directories from environment variables.
        // Fallback to default literal values if the variables are not set.
        string sourceDir = Environment.GetEnvironmentVariable("SOURCE_DIR") ?? "source";
        string destDir = Environment.GetEnvironmentVariable("DEST_DIR") ?? "dest";

        // Verify that the source directory exists.
        if (!Directory.Exists(sourceDir))
        {
            Console.Error.WriteLine($"Source directory does not exist: {sourceDir}");
            return;
        }

        // Ensure the destination directory exists.
        try
        {
            Directory.CreateDirectory(destDir);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create destination directory '{destDir}': {ex.Message}");
            return;
        }

        // Process each Visio file in the source directory.
        string[] diagramFiles = Directory.GetFiles(sourceDir, "*.vsdx");
        foreach (string inputPath in diagramFiles)
        {
            // Load the diagram.
            Diagram diagram;
            try
            {
                diagram = new Diagram(inputPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load diagram '{inputPath}': {ex.Message}");
                continue;
            }

            // Determine output path.
            string outputPath = Path.Combine(destDir, Path.GetFileName(inputPath));

            // Save the diagram to the destination directory.
            try
            {
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Successfully saved: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to save diagram to '{outputPath}': {ex.Message}");
            }
        }
    }
}