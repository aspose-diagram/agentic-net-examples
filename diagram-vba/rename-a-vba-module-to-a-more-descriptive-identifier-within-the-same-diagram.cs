using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio macro-enabled diagram
        string inputPath = "input.vsdx";
        // Output diagram with renamed VBA module (must be macro-enabled format)
        string outputPath = "output.vsdm";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define old and new module names
                string oldModuleName = "Module1";
                string newModuleName = "DescriptiveModule";

                // Locate the module to rename
                VbaModule targetModule = null;
                foreach (VbaModule module in diagram.VbaProject.Modules)
                {
                    if (module.Name.Equals(oldModuleName, StringComparison.OrdinalIgnoreCase))
                    {
                        targetModule = module;
                        break;
                    }
                }

                if (targetModule == null)
                {
                    Console.Error.WriteLine($"VBA module '{oldModuleName}' not found.");
                    return;
                }

                // Rename the module
                targetModule.Name = newModuleName;

                // Save the updated diagram preserving VBA (macro-enabled format)
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
                Console.WriteLine($"Module renamed from '{oldModuleName}' to '{newModuleName}' and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}