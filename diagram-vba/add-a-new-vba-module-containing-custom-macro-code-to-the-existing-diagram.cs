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

        // Verify that the input diagram exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Add a new procedural VBA module named "MyModule".
                int moduleIndex = diagram.VbaProject.Modules.Add(VbaModuleType.Procedural, "MyModule");

                // Retrieve the newly added module.
                VbaModule vbaModule = diagram.VbaProject.Modules[moduleIndex];

                // Define the VBA macro code.
                string macroCode = @"
Sub MyMacro()
    MsgBox ""Hello from Aspose.Diagram!""
End Sub
";

                // Assign the macro code to the module.
                vbaModule.Codes = macroCode.Trim();

                // Save the diagram in macro‑enabled format.
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}