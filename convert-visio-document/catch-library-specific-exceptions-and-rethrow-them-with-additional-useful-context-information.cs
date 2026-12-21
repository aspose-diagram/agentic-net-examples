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
                // Example modification: set the background color of the first page (if any).
                if (diagram.Pages.Count > 0)
                {
                    // No BOOL properties are used here, but this shows where they would be set.
                }

                try
                {
                    // Save the diagram to the output path.
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
                catch (DiagramException dex)
                {
                    // Rethrow with additional context while preserving the original exception.
                    throw new Exception($"Failed to save diagram to '{outputPath}'. See inner exception for details.", dex);
                }
            }
        }
        catch (DiagramException dex)
        {
            // Rethrow with additional context for loading errors.
            throw new Exception($"Failed to load diagram from '{inputPath}'. See inner exception for details.", dex);
        }
        catch (Exception ex)
        {
            // General exception handling with context.
            throw new Exception($"An unexpected error occurred while processing the diagram '{inputPath}'.", ex);
        }
    }
}