using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define required library version (major, minor, build, revision)
        Version requiredVersion = new Version(23, 9, 0, 0);

        // Retrieve the actual Aspose.Diagram assembly version at runtime
        Version actualVersion = typeof(Diagram).Assembly.GetName().Version;

        // Compare versions and abort if the library is older than required
        if (actualVersion == null || actualVersion < requiredVersion)
        {
            Console.Error.WriteLine($"Aspose.Diagram version {requiredVersion} or newer is required. Detected version: {actualVersion}");
            return;
        }

        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Save the diagram as PDF
            diagram.Save(outputPath, SaveFileFormat.Pdf);
        }
        catch (Exception ex)
        {
            // Write any Aspose or I/O errors to the error console
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}