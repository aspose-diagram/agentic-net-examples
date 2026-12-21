using System;
using System.IO;
using System.Reflection;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;

        // Load the diagram with error handling
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Modify a writable built‑in property (Title)
        try
        {
            diagram.DocumentProps.Title = "Updated Title";
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error modifying Title property: {ex.Message}");
        }

        // Attempt to modify a read‑only built‑in property (Version) via reflection
        try
        {
            PropertyInfo versionProp = typeof(Diagram).GetProperty("Version", BindingFlags.Instance | BindingFlags.Public);
            if (versionProp != null)
            {
                // This will throw because the property is read‑only
                versionProp.SetValue(diagram, "1.0.0");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Caught exception while modifying read‑only Version property: {ex.Message}");
        }

        // Attempt to modify another read‑only built‑in property (BuildNumberCreated) via reflection
        try
        {
            PropertyInfo buildProp = typeof(DocumentProperties).GetProperty("BuildNumberCreated", BindingFlags.Instance | BindingFlags.Public);
            if (buildProp != null)
            {
                // Property expects a string; using a string value to avoid type mismatch
                buildProp.SetValue(diagram.DocumentProps, "9999");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Caught exception while modifying read‑only BuildNumberCreated property: {ex.Message}");
        }

        // Save the diagram with error handling
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}