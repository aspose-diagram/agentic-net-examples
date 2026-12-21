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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // EventCalc cell is not supported by Aspose.Diagram.
                // Use the EventDrop cell as a substitute for demonstration purposes.
                Console.WriteLine("EventCalc cell is not supported; using EventDrop for conditional formatting.");

                // Iterate through all pages and shapes in the diagram
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve the formula string from the supported EventDrop cell
                        string formula = shape.Event.EventDrop.Ufe.F ?? string.Empty;

                        // Simple condition: if the formula contains the word "TRUE" (case‑insensitive)
                        if (formula.IndexOf("TRUE", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Apply conditional formatting: red dashed line
                            shape.Line.LinePattern.Value = LinePatternValue.Dash;
                            shape.Line.LineWeight.Value = 0.03;               // line weight in inches
                            shape.Line.LineColor.Value = "#FF0000";           // red color (hex string)
                        }
                        else
                        {
                            // Default formatting: solid black line
                            shape.Line.LinePattern.Value = LinePatternValue.Solid;
                            shape.Line.LineWeight.Value = 0.01;               // default line weight
                            shape.Line.LineColor.Value = "#000000";           // black color (hex string)
                        }
                    }
                }

                // Save the modified diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}