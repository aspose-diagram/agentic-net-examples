using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path (saved only if loading succeeds)
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram? diagram = null;

        // Attempt to load the diagram with error handling for corrupted master definitions
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            // Log the exception details to the error stream
            Console.Error.WriteLine($"Failed to load diagram '{inputPath}'. Exception: {ex.Message}");
            // Optionally, you could perform additional cleanup or fallback logic here
            return;
        }

        // If loading succeeded, optionally save the diagram to a new file
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram to '{outputPath}'. Exception: {ex.Message}");
        }
        finally
        {
            // Dispose the diagram if it implements IDisposable
            if (diagram is IDisposable disposableDiagram)
            {
                disposableDiagram.Dispose();
            }
        }
    }
}