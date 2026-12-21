using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output macro‑enabled file.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdm";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // VBA macro that makes each page square by setting height = width.
                string macroCode = @"
Sub MakePagesSquare()
    Dim pg As Page
    For Each pg In ThisDocument.Pages
        pg.PageSheet.PageProps.PageHeight.Value = pg.PageSheet.PageProps.PageWidth.Value
    Next pg
End Sub
";

                // Add a new procedural module containing the macro.
                int moduleIndex = diagram.VbaProject.Modules.Add(VbaModuleType.Procedural, "Module1");
                VbaModule module = diagram.VbaProject.Modules[moduleIndex];
                module.Codes = macroCode;

                // Save the diagram as a macro‑enabled Visio file.
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}