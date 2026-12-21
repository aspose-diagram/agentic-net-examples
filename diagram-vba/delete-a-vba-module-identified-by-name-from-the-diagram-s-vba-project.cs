using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (macro-enabled) and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdm";
        // Name of the VBA module to delete
        string moduleName = "ModuleToDelete";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the VBA project
            VbaProject vbaProject = diagram.VbaProject;
            if (vbaProject == null)
            {
                Console.WriteLine("No VBA project found in the diagram.");
            }
            else
            {
                // Output basic VBA project information
                Console.WriteLine($"VBA Project Name: {vbaProject.Name}");
                Console.WriteLine($"Is Signed: {vbaProject.IsSigned}");
                Console.WriteLine($"Is Protected: {vbaProject.IsProtected}");
                Console.WriteLine("Signer details are not exposed by the API.");

                // List existing modules before deletion
                Console.WriteLine("Existing VBA modules:");
                foreach (VbaModule mod in vbaProject.Modules)
                {
                    Console.WriteLine($"- {mod.Name}");
                }

                // Find the module by name and remove it using index-based removal
                bool removed = false;
                for (int i = 0; i < vbaProject.Modules.Count; i++)
                {
                    VbaModule mod = vbaProject.Modules[i];
                    if (string.Equals(mod.Name, moduleName, StringComparison.OrdinalIgnoreCase))
                    {
                        vbaProject.Modules.RemoveAt(i);
                        Console.WriteLine($"Module '{moduleName}' has been removed.");
                        removed = true;
                        break;
                    }
                }

                if (!removed)
                {
                    Console.WriteLine($"Module '{moduleName}' was not found.");
                }

                // List remaining modules after deletion
                Console.WriteLine("Remaining VBA modules:");
                foreach (VbaModule mod in vbaProject.Modules)
                {
                    Console.WriteLine($"- {mod.Name}");
                }
            }

            // Save the modified diagram in a macro-enabled format
            diagram.Save(outputPath, SaveFileFormat.Vsdm);
            Console.WriteLine($"Diagram saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}