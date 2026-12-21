using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing VBA project
        string inputPath = "input.vsdx";
        // Output Visio file after VBA compression (macros removed)
        string outputPath = "output.vsdx";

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
                // Check if the diagram has a VBA project
                if (diagram.VbaProject != null)
                {
                    // Output basic VBA project information
                    Console.WriteLine($"VBA Project Name: {diagram.VbaProject.Name}");
                    Console.WriteLine($"Is Signed: {diagram.VbaProject.IsSigned}");
                    Console.WriteLine($"Is Protected: {diagram.VbaProject.IsProtected}");

                    // List all VBA modules
                    foreach (VbaModule module in diagram.VbaProject.Modules)
                    {
                        Console.WriteLine($"Module: {module.Name}");
                    }

                    // Remove the VBA project to reduce file size
                    diagram.RemoveMacro();
                }
                else
                {
                    Console.WriteLine("No VBA project found in the diagram.");
                }

                // Save the modified diagram (macros removed) in a non‑macro format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved without VBA project to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}