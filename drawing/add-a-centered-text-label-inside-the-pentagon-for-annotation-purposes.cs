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
                // Iterate through all pages to find the pentagon shape
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Check if the shape uses the "Pentagon" master
                        if (shape.Master != null && shape.Master.Name == "Pentagon")
                        {
                            // Clear any existing text
                            shape.Text.Value.Clear();

                            // Add the centered annotation text
                            shape.Text.Value.Add(new Txt("Annotation"));

                            // Set vertical alignment to middle
                            shape.TextBlock.VerticalAlign.Value = VerticalAlignValue.Middle;

                            // Align the text block to the shape bounds
                            shape.TextXForm.TxtPinX.Value = shape.XForm.PinX.Value;
                            shape.TextXForm.TxtPinY.Value = shape.XForm.PinY.Value;
                            shape.TextXForm.TxtWidth.Value = shape.XForm.Width.Value;
                            shape.TextXForm.TxtHeight.Value = shape.XForm.Height.Value;

                            // No need to continue after the first pentagon is processed
                            break;
                        }
                    }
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