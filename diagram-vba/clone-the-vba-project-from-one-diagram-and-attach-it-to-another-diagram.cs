using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Source diagram containing the VBA project to copy
        string inputPath = "source.vsdx";
        // Target diagram that will receive the cloned VBA project
        string secondPath = "target.vsdx";
        // Output diagram after attaching the cloned VBA project
        string outputPath = "output.vsdm";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the source diagram (contains the VBA project to clone)
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Load the target diagram (will receive the cloned VBA project)
                using (Diagram targetDiagram = new Diagram(secondPath))
                {
                    // Ensure the source diagram actually has a VBA project
                    if (sourceDiagram.VbaProject == null)
                    {
                        Console.Error.WriteLine("Source diagram does not contain a VBA project.");
                        return;
                    }

                    // Ensure the target diagram has a VBA project container
                    if (targetDiagram.VbaProject == null)
                    {
                        Console.Error.WriteLine("Target diagram does not contain a VBA project container.");
                        return;
                    }

                    // Clone each VBA module from source to target
                    foreach (VbaModule srcModule in sourceDiagram.VbaProject.Modules)
                    {
                        // Add a new module to the target with the same type and name
                        int newIndex = targetDiagram.VbaProject.Modules.Add(srcModule.Type, srcModule.Name);
                        // Retrieve the newly added module
                        VbaModule tgtModule = targetDiagram.VbaProject.Modules[newIndex];
                        // Copy the VBA source code
                        tgtModule.Codes = srcModule.Codes;
                    }

                    // Copy VBA references (registered references only as a safe fallback)
                    foreach (VbaProjectReference srcRef in sourceDiagram.VbaProject.References)
                    {
                        if (srcRef.Type == VbaProjectReferenceType.Registered)
                        {
                            targetDiagram.VbaProject.References.AddRegisteredReference(srcRef.Name, srcRef.Libid);
                        }
                        // Other reference types can be added similarly if needed
                    }

                    // Save the modified target diagram with the cloned VBA project.
                    // Use a macro‑enabled format to preserve the VBA project.
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdm);
                }
            }

            // Output basic information about the cloned VBA project
            using (Diagram resultDiagram = new Diagram(outputPath))
            {
                Console.WriteLine($"Cloned VBA project name: {resultDiagram.VbaProject?.Name ?? "<none>"}");
                Console.WriteLine($"Number of modules in cloned project: {resultDiagram.VbaProject?.Modules?.Count ?? 0}");
                Console.WriteLine($"Is the cloned project signed? {resultDiagram.VbaProject?.IsSigned}");
                Console.WriteLine($"Is the cloned project protected? {resultDiagram.VbaProject?.IsProtected}");
                Console.WriteLine("Modules:");
                if (resultDiagram.VbaProject != null)
                {
                    foreach (VbaModule module in resultDiagram.VbaProject.Modules)
                    {
                        int lineCount = 0;
                        if (!string.IsNullOrEmpty(module.Codes))
                        {
                            lineCount = module.Codes.Split('\n').Length;
                        }
                        Console.WriteLine($"- {module.Name} (Lines of code: {lineCount})");
                    }
                }
                Console.WriteLine("Note: Signer details are not exposed by the API.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
