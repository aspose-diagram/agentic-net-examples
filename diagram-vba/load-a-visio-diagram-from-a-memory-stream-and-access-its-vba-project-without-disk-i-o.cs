using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path (loaded into memory)
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Read the file into a byte array and create a memory stream
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream memoryStream = new MemoryStream(fileBytes))
            {
                // Load the diagram directly from the memory stream
                using (Diagram diagram = new Diagram(memoryStream))
                {
                    // Access the VBA project (read‑only)
                    VbaProject vbaProject = diagram.VbaProject;

                    // Output basic VBA project information
                    Console.WriteLine($"VBA Project Name: {vbaProject.Name}");
                    Console.WriteLine($"Is Signed: {vbaProject.IsSigned}");
                    Console.WriteLine($"Is Protected: {vbaProject.IsProtected}");

                    // List all VBA modules and their code
                    Console.WriteLine("VBA Modules:");
                    foreach (VbaModule module in vbaProject.Modules)
                    {
                        Console.WriteLine($"- Module Name: {module.Name}");
                        Console.WriteLine("  Code:");
                        Console.WriteLine(module.Codes);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}