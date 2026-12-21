using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must be macro-enabled or contain VBA project)
        string inputPath = "input.vsdx";
        // Output file will be saved as macro-enabled format
        string outputPath = "output.vsdm";

        // Verify the input file exists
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

            // Name of the module to update
            string targetModuleName = "Module1";

            // Locate the module index by name
            int moduleIndex = -1;
            for (int i = 0; i < vbaProject.Modules.Count; i++)
            {
                VbaModule mod = vbaProject.Modules[i];
                if (string.Equals(mod.Name, targetModuleName, StringComparison.OrdinalIgnoreCase))
                {
                    moduleIndex = i;
                    break;
                }
            }

            if (moduleIndex == -1)
            {
                Console.Error.WriteLine($"VBA module '{targetModuleName}' not found.");
                return;
            }

            // Replace the module's code with new macro statements
            VbaModule targetModule = vbaProject.Modules[moduleIndex];
            string newMacroCode = @"Attribute VB_Name = ""Module1""
Sub NewMacro()
    MsgBox ""Hello from updated macro!""
End Sub";
            targetModule.Codes = newMacroCode;

            // Save the diagram using a macro-enabled format
            diagram.Save(outputPath, SaveFileFormat.Vsdm);
            Console.WriteLine($"Diagram saved with updated VBA module to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}