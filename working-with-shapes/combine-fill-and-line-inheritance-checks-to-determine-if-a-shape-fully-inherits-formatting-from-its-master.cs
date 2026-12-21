using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Process only shapes that have a master (i.e., can inherit formatting)
                    if (shape.Master == null)
                        continue;

                    bool fillInherited = false;
                    bool lineInherited = false;

                    // ----- Fill inheritance check -----
                    // Compare foreground color, background color, and pattern
                    bool foregndMatch = shape.Fill.FillForegnd.Value == shape.InheritFill.FillForegnd.Value;
                    bool bkgndMatch = shape.Fill.FillBkgnd.Value == shape.InheritFill.FillBkgnd.Value;
                    bool patternMatch = shape.Fill.FillPattern.Value == shape.InheritFill.FillPattern.Value;

                    // If all fill components match, the fill is inherited
                    fillInherited = foregndMatch && bkgndMatch && patternMatch;

                    // ----- Line inheritance check -----
                    // Compare line color, weight, and pattern
                    bool lineColorMatch = shape.Line.LineColor.Value == shape.InheritLine.LineColor.Value;
                    bool lineWeightMatch = shape.Line.LineWeight.Value == shape.InheritLine.LineWeight.Value;
                    bool linePatternMatch = shape.Line.LinePattern.Value == shape.InheritLine.LinePattern.Value;

                    // If all line components match, the line is inherited
                    lineInherited = lineColorMatch && lineWeightMatch && linePatternMatch;

                    // Determine if both fill and line are fully inherited
                    if (fillInherited && lineInherited)
                    {
                        Console.WriteLine($"Shape ID {shape.ID} fully inherits formatting from its master.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}