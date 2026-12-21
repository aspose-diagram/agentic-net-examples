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
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output Visio file (macro-enabled to preserve VBA)
        string outputPath = "output.vsdm";

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the VBA project (may be null if no macros)
            VbaProject? vbaProject = diagram.VbaProject;
            if (vbaProject == null)
            {
                Console.WriteLine("No VBA project found in the diagram.");
            }
            else
            {
                // Define the deprecated function name and its replacement
                string deprecatedFunction = "OldFunctionName";
                string updatedFunction = "NewFunctionName";

                // Iterate through all VBA modules and replace the function name
                foreach (VbaModule module in vbaProject.Modules)
                {
                    if (!string.IsNullOrEmpty(module.Codes))
                    {
                        // Replace all occurrences of the deprecated name
                        string updatedCode = module.Codes.Replace(deprecatedFunction, updatedFunction);
                        module.Codes = updatedCode;
                    }
                }

                Console.WriteLine("VBA modules have been updated.");
            }

            // Save the diagram preserving macros
            diagram.Save(outputPath, SaveFileFormat.Vsdm);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}