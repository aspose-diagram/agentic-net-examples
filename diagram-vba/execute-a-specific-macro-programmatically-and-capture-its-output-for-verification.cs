using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdm";
        string outputPath = "output.vsdm";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the macro-enabled Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Access the VBA project.
            VbaProject vbaProject = diagram.VbaProject;

            // TODO: Execute a specific macro within the VBA project.
            // Aspose.Diagram does not provide a direct API to run VBA macros.
            // If such functionality becomes available, invoke the macro here
            // and capture its output (e.g., return value, written file, etc.).

            // For demonstration, list all VBA modules and their code.
            Console.WriteLine("VBA Modules in the diagram:");
            foreach (VbaModule module in vbaProject.Modules)
            {
                Console.WriteLine($"- Module Name: {module.Name}");
                Console.WriteLine("  Code:");
                Console.WriteLine(module.Codes);
                Console.WriteLine();
            }

            // Save the diagram (unchanged) to the output path.
            diagram.Save(outputPath, SaveFileFormat.Vsdm);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}