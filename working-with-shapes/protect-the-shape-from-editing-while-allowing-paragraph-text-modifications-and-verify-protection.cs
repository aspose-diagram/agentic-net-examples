using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page and one shape
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            Page page = diagram.Pages[0];
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The first page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the first page
            Shape shape = page.Shapes[0];

            // Apply protection to the shape:
            // Lock all aspects except text editing (LockTextEdit = FALSE)
            shape.Protection.LockAspect.Value = BOOL.True;
            shape.Protection.LockBegin.Value = BOOL.True;
            shape.Protection.LockCalcWH.Value = BOOL.True;
            shape.Protection.LockCrop.Value = BOOL.True;
            shape.Protection.LockCustProp.Value = BOOL.True;
            shape.Protection.LockDelete.Value = BOOL.True;
            shape.Protection.LockEnd.Value = BOOL.True;
            shape.Protection.LockFormat.Value = BOOL.True;
            shape.Protection.LockFromGroupFormat.Value = BOOL.True;
            shape.Protection.LockGroup.Value = BOOL.True;
            shape.Protection.LockHeight.Value = BOOL.True;
            shape.Protection.LockMoveX.Value = BOOL.True;
            shape.Protection.LockMoveY.Value = BOOL.True;
            shape.Protection.LockRotate.Value = BOOL.True;
            shape.Protection.LockSelect.Value = BOOL.True;
            shape.Protection.LockTextEdit.Value = BOOL.False; // Allow text editing
            shape.Protection.LockThemeColors.Value = BOOL.True;
            shape.Protection.LockThemeEffects.Value = BOOL.True;
            shape.Protection.LockVtxEdit.Value = BOOL.True;
            shape.Protection.LockWidth.Value = BOOL.True;

            // Verify protection settings by outputting each lock state
            Console.WriteLine("Verification of shape protection settings:");
            Console.WriteLine($"LockAspect: {shape.Protection.LockAspect.Value}");
            Console.WriteLine($"LockBegin: {shape.Protection.LockBegin.Value}");
            Console.WriteLine($"LockCalcWH: {shape.Protection.LockCalcWH.Value}");
            Console.WriteLine($"LockCrop: {shape.Protection.LockCrop.Value}");
            Console.WriteLine($"LockCustProp: {shape.Protection.LockCustProp.Value}");
            Console.WriteLine($"LockDelete: {shape.Protection.LockDelete.Value}");
            Console.WriteLine($"LockEnd: {shape.Protection.LockEnd.Value}");
            Console.WriteLine($"LockFormat: {shape.Protection.LockFormat.Value}");
            Console.WriteLine($"LockFromGroupFormat: {shape.Protection.LockFromGroupFormat.Value}");
            Console.WriteLine($"LockGroup: {shape.Protection.LockGroup.Value}");
            Console.WriteLine($"LockHeight: {shape.Protection.LockHeight.Value}");
            Console.WriteLine($"LockMoveX: {shape.Protection.LockMoveX.Value}");
            Console.WriteLine($"LockMoveY: {shape.Protection.LockMoveY.Value}");
            Console.WriteLine($"LockRotate: {shape.Protection.LockRotate.Value}");
            Console.WriteLine($"LockSelect: {shape.Protection.LockSelect.Value}");
            Console.WriteLine($"LockTextEdit (should be FALSE): {shape.Protection.LockTextEdit.Value}");
            Console.WriteLine($"LockThemeColors: {shape.Protection.LockThemeColors.Value}");
            Console.WriteLine($"LockThemeEffects: {shape.Protection.LockThemeEffects.Value}");
            Console.WriteLine($"LockVtxEdit: {shape.Protection.LockVtxEdit.Value}");
            Console.WriteLine($"LockWidth: {shape.Protection.LockWidth.Value}");

            // Attempt to modify the shape's text (allowed because LockTextEdit is FALSE)
            shape.Text.Value.Add(new Txt("Added text after protection."));

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}