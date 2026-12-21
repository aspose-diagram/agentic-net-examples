using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio macro-enabled file
        string inputPath = "input.vsdm";
        // Name of the VBA module to extract
        string moduleName = "Module1";
        // Output .bas file path
        string outputPath = "module.bas";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains a VBA project
                if (diagram.VbaProject == null)
                {
                    Console.Error.WriteLine("The diagram does not contain a VBA project.");
                    return;
                }

                // Find the specified module by name
                VbaModule? targetModule = null;
                foreach (VbaModule module in diagram.VbaProject.Modules)
                {
                    if (module.Name == moduleName)
                    {
                        targetModule = module;
                        break;
                    }
                }

                if (targetModule == null)
                {
                    Console.Error.WriteLine($"VBA module '{moduleName}' not found.");
                    return;
                }

                // Extract the VBA code and write it to a .bas file
                string code = targetModule.Codes ?? string.Empty;
                File.WriteAllText(outputPath, code);
                Console.WriteLine($"Module '{moduleName}' extracted to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}