using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input files – one VDX and one VSDX diagram.
        string inputVdxPath = "input.vdx";
        string inputVsdxPath = "input.vsdx";

        // Output files – both diagrams will be saved as VSDX.
        string outputFromVdxPath = "output_from_vdx.vsdx";
        string outputFromVsdxPath = "output_from_vsdx.vsdx";

        // Verify input files exist.
        if (!File.Exists(inputVdxPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputVdxPath}");
            return;
        }
        if (!File.Exists(inputVsdxPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputVsdxPath}");
            return;
        }

        // Load and process the VDX diagram.
        try
        {
            using (Diagram diagramVdx = LoadDiagramWithAutoDetection(inputVdxPath))
            {
                // Save the loaded diagram as VSDX.
                diagramVdx.Save(outputFromVdxPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"VDX diagram saved as VSDX to: {outputFromVdxPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing VDX file: {ex.Message}");
        }

        // Load and process the VSDX diagram.
        try
        {
            using (Diagram diagramVsdx = LoadDiagramWithAutoDetection(inputVsdxPath))
            {
                // Save the loaded diagram as VSDX (could be a different format if needed).
                diagramVsdx.Save(outputFromVsdxPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"VSDX diagram saved as VSDX to: {outputFromVsdxPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing VSDX file: {ex.Message}");
        }
    }

    /// <summary>
    /// Loads a Visio diagram from the specified path, automatically detecting VDX or VSDX format.
    /// </summary>
    /// <param name="path">Path to the Visio file.</param>
    /// <returns>Diagram instance wrapped in a using block.</returns>
    private static Diagram LoadDiagramWithAutoDetection(string path)
    {
        // Determine file extension for format detection.
        string extension = Path.GetExtension(path).ToLowerInvariant();

        // Prepare load options based on detected format.
        LoadOptions loadOptions = new LoadOptions();

        if (extension == ".vdx")
        {
            loadOptions.LoadFormat = LoadFileFormat.Vdx;
        }
        else if (extension == ".vsdx")
        {
            loadOptions.LoadFormat = LoadFileFormat.Vsdx;
        }
        else
        {
            // If format is unknown, rely on default auto-detection.
            return new Diagram(path);
        }

        // Load the diagram with the specified options.
        return new Diagram(path, loadOptions);
    }
}