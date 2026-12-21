using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file names.
        string inputPath = "input.vsdx";
        if (!System.IO.File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }
        string outputPath = "output.vsdx";

        // Resolve the relative input path to an absolute path.
        string absoluteInputPath = Path.GetFullPath(inputPath);

        // Verify that the input file exists.
        if (!File.Exists(absoluteInputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram using the absolute path.
            using (Diagram diagram = new Diagram(absoluteInputPath))
            {
                // Perform any processing on the diagram here if needed.

                // Save the diagram to the specified output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or saving.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}