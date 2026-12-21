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
        // Output Visio file with macro (macro-enabled format)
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
                // Ensure the diagram has a VBA project; if not, cannot add macro
                if (diagram.VbaProject == null)
                {
                    Console.Error.WriteLine("The diagram does not contain a VBA project. Cannot add macro.");
                    return;
                }

                // VBA macro code that flips fill inheritance for selected shapes
                string macroCode = @"
Sub FlipFillInheritance()
    Dim shp As Visio.Shape
    For Each shp In Application.ActiveWindow.Selection
        Dim fillFormula As String
        fillFormula = shp.CellsU(""FillForegnd"").FormulaU
        If LCase(fillFormula) = LCase(""INHERITED()"") Then
            ' Disable inheritance by setting a solid white fill
            shp.CellsU(""FillForegnd"").FormulaU = ""#FFFFFF""
        Else
            ' Enable inheritance
            shp.CellsU(""FillForegnd"").FormulaU = ""INHERITED()""
        End If
    Next shp
End Sub
";

                // Add a new procedural VBA module and set its code
                int moduleIndex = diagram.VbaProject.Modules.Add(VbaModuleType.Procedural, "FlipFillInheritance");
                VbaModule module = diagram.VbaProject.Modules[moduleIndex];
                module.Codes = macroCode;

                // Save the diagram in macro-enabled format
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}