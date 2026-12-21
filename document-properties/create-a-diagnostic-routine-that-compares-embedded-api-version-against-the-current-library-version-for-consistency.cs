using System;
using System.IO;
using System.Reflection;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the specified file.
            Diagram diagram = new Diagram(inputPath);

            // Retrieve the embedded API version from the diagram.
            string embeddedVersion = diagram.Version;

            // Get the current Aspose.Diagram library version via reflection.
            string libraryVersion = typeof(Diagram).Assembly.GetName().Version?.ToString() ?? "unknown";

            // Compare the versions and output the result.
            if (embeddedVersion == libraryVersion)
            {
                Console.WriteLine($"Version match: {embeddedVersion}");
            }
            else
            {
                Console.WriteLine($"Version mismatch. Embedded: {embeddedVersion}, Library: {libraryVersion}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}