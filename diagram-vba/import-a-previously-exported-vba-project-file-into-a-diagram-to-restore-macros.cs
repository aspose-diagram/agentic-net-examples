using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path (macro-enabled or regular)
        string inputPath = "input.vsdx";
        // Exported VBA project file path
        string vbaPath = "project.vba";
        // Output diagram path (must be macro-enabled to retain VBA)
        string outputPath = "output.vsdm";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(vbaPath))
        {
            Console.Error.WriteLine($"VBA project file does not exist: {vbaPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read the exported VBA project content
                string vbaCode = File.ReadAllText(vbaPath);

                // Add a new procedural VBA module and set its code
                int moduleIndex = diagram.VbaProject.Modules.Add(VbaModuleType.Procedural, "ImportedModule");
                var vbaModule = diagram.VbaProject.Modules[moduleIndex];
                vbaModule.Codes = vbaCode;

                // Save the diagram in a macro-enabled format to preserve the VBA project
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
            }

            Console.WriteLine("VBA project imported and diagram saved successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}