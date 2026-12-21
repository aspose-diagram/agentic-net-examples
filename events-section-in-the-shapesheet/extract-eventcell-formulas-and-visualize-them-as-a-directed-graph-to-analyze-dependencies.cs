using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output DOT file path for graph visualization
        string outputPath = "output.dot";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // StringBuilder to construct DOT graph content
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("digraph EventDependencies {");

            // Regular expression to find shape references like Sheet.1, Sheet.42 etc.
            Regex sheetRefRegex = new Regex(@"Sheet\.(\d+)", RegexOptions.Compiled);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    long shapeId = shape.ID;

                    // Define a node for the current shape
                    sb.AppendLine($"  \"{shapeId}\" [label=\"Shape {shapeId}\"];");

                    // Helper local function to process a formula string
                    void ProcessFormula(string formula)
                    {
                        if (string.IsNullOrEmpty(formula))
                            return;

                        // Find all referenced shape IDs in the formula
                        MatchCollection matches = sheetRefRegex.Matches(formula);
                        foreach (Match match in matches)
                        {
                            if (match.Groups.Count > 1 && long.TryParse(match.Groups[1].Value, out long targetId))
                            {
                                // Add an edge from current shape to the referenced shape
                                sb.AppendLine($"  \"{shapeId}\" -> \"{targetId}\";");
                            }
                        }
                    }

                    // Extract formulas from supported event cells
                    try
                    {
                        string dblClickFormula = shape.Event.EventDblClick.Ufe.F;
                        ProcessFormula(dblClickFormula);
                    }
                    catch { /* ignore missing event cell */ }

                    try
                    {
                        string dropFormula = shape.Event.EventDrop.Ufe.F;
                        ProcessFormula(dropFormula);
                    }
                    catch { /* ignore missing event cell */ }

                    try
                    {
                        string xfModFormula = shape.Event.EventXFMod.Ufe.F;
                        ProcessFormula(xfModFormula);
                    }
                    catch { /* ignore missing event cell */ }

                    try
                    {
                        string multiDropFormula = shape.Event.EventMultiDrop.Ufe.F;
                        ProcessFormula(multiDropFormula);
                    }
                    catch { /* ignore missing event cell */ }

                    try
                    {
                        string theTextFormula = shape.Event.TheText.Ufe.F;
                        ProcessFormula(theTextFormula);
                    }
                    catch { /* ignore missing event cell */ }

                    try
                    {
                        string theDataFormula = shape.Event.TheData.Ufe.F;
                        ProcessFormula(theDataFormula);
                    }
                    catch { /* ignore missing event cell */ }
                }
            }

            sb.AppendLine("}");

            // Write the DOT graph to the output file
            File.WriteAllText(outputPath, sb.ToString());
            Console.WriteLine($"Event dependency graph saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}