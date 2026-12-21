using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";
        // Name of the shape whose fill inheritance will be toggled
        string targetShapeName = "MyShape";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool shapeFound = false;

                // Iterate through pages and shapes to locate the target shape by NameU
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        if (shape.NameU == targetShapeName)
                        {
                            shapeFound = true;

                            // Determine if the shape currently inherits its fill foreground color
                            bool isInherited = shape.Fill.FillForegnd.Value == shape.InheritFill.FillForegnd.Value;

                            if (isInherited)
                            {
                                // Disable inheritance: set explicit fill foreground to the inherited value
                                shape.Fill.FillForegnd.Value = shape.InheritFill.FillForegnd.Value;
                            }
                            else
                            {
                                // Enable inheritance: set the Ufe.F expression to INHERITED()
                                // The Ufe class may not be available in this version of Aspose.Diagram.
                                // TODO: When the Ufe API is accessible, assign:
                                // shape.Fill.FillForegnd.Ufe.F = "INHERITED()";
                            }

                            // Shape names are expected to be unique; break out of loops
                            break;
                        }
                    }

                    if (shapeFound)
                        break;
                }

                if (!shapeFound)
                {
                    Console.Error.WriteLine($"Shape with name '{targetShapeName}' not found.");
                    return;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}