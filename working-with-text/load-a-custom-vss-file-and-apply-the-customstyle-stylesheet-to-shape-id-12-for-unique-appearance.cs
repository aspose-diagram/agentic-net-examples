using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths
        string inputPath = "input.vsdx";
        string stencilPath = "custom.vss";
        string outputPath = "output.vsdx";

        // Verify input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify stencil file exists
        if (!File.Exists(stencilPath))
        {
            Console.Error.WriteLine($"Stencil file does not exist: {stencilPath}");
            return;
        }

        try
        {
            // Load the main diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load the stencil diagram (contains the stylesheet)
                using (Diagram stencil = new Diagram(stencilPath))
                {
                    // Find the stylesheet named "CustomStyle" in the stencil
                    StyleSheet sourceStyle = null;
                    foreach (StyleSheet ss in stencil.StyleSheets)
                    {
                        if (ss.Name == "CustomStyle")
                        {
                            sourceStyle = ss;
                            break;
                        }
                    }

                    if (sourceStyle == null)
                    {
                        Console.Error.WriteLine("CustomStyle stylesheet not found in the stencil file.");
                        return;
                    }

                    // Adjust the ID to avoid conflicts and add the stylesheet to the main diagram
                    sourceStyle.ID = diagram.StyleSheets.Count + 1;
                    diagram.StyleSheets.Add(sourceStyle);
                }

                // Retrieve shape with ID 12 from the first page
                long targetShapeId = 12;
                Shape targetShape = diagram.Pages[0].Shapes.GetShape(targetShapeId);

                // Apply the custom stylesheet to the shape's text, fill, and line styles
                // The stylesheet was added as the last item in the collection
                StyleSheet appliedStyle = diagram.StyleSheets[diagram.StyleSheets.Count - 1];
                targetShape.TextStyle = appliedStyle;
                targetShape.FillStyle = appliedStyle;
                targetShape.LineStyle = appliedStyle;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
