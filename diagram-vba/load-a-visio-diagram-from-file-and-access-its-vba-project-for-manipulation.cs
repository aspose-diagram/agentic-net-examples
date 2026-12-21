using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        // Output file preserving VBA macros
        string outputPath = "output.vsdm";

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
                // Access the VBA project
                VbaProject vbaProject = diagram.VbaProject;

                // Output basic VBA project information
                Console.WriteLine($"VBA Project Name: {vbaProject.Name}");
                Console.WriteLine($"Is Signed: {vbaProject.IsSigned}");
                Console.WriteLine($"Is Protected: {vbaProject.IsProtected}");

                // List existing VBA modules and their code
                foreach (VbaModule module in vbaProject.Modules)
                {
                    Console.WriteLine($"Module Name: {module.Name}");
                    Console.WriteLine("Code:");
                    Console.WriteLine(module.Codes);
                    Console.WriteLine("---");
                }

                // Add a new procedural VBA module
                int newModuleIndex = vbaProject.Modules.Add(VbaModuleType.Procedural, "SampleModule");
                VbaModule newModule = vbaProject.Modules[newModuleIndex];
                newModule.Codes = "Sub SampleMacro()\n    MsgBox \"Hello from new module!\"\nEnd Sub";
                Console.WriteLine($"Added new module: {newModule.Name}");

                // Save the diagram preserving macros (macro-enabled format)
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}