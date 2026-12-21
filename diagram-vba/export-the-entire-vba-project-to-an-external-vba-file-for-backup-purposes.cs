using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input macro-enabled Visio file and output VBA backup file
        string inputPath = "input.vsdm";
        string outputPath = "output.vba";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Access the VBA project
                VbaProject vbaProject = diagram.VbaProject;
                if (vbaProject == null)
                {
                    Console.Error.WriteLine("No VBA project found in the diagram.");
                    return;
                }

                // Open writer for the backup file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    // Write basic project information
                    writer.WriteLine($"' VBA Project Name: {vbaProject.Name}");
                    writer.WriteLine($"' Is Signed: {vbaProject.IsSigned}");
                    writer.WriteLine($"' Is Protected: {vbaProject.IsProtected}");
                    writer.WriteLine();

                    // Export VBA references
                    writer.WriteLine("' References");
                    for (int i = 0; i < vbaProject.References.Count; i++)
                    {
                        var reference = vbaProject.References[i];
                        writer.WriteLine($"' Name: {reference.Name}, Libid: {reference.Libid}, Type: {reference.Type}");
                    }
                    writer.WriteLine();

                    // Export each VBA module
                    writer.WriteLine("' Modules");
                    foreach (VbaModule module in vbaProject.Modules)
                    {
                        writer.WriteLine($"' Module: {module.Name}");
                        writer.WriteLine(module.Codes);
                        writer.WriteLine();
                    }
                }

                Console.WriteLine($"VBA project exported successfully to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error during VBA export: {ex.Message}");
            }
        }
    }
}