using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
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

            // Define expected alignments according to the style guide
            // Horizontal alignment expected value
            HorzAlignValue expectedHorz = HorzAlignValue.Center;
            // Vertical alignment expected value
            VerticalAlignValue expectedVert = VerticalAlignValue.Middle;

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check vertical alignment of the text block
                    if (shape.TextBlock != null && shape.TextBlock.VerticalAlign != null)
                    {
                        VerticalAlignValue actualVert = shape.TextBlock.VerticalAlign.Value;
                        if (actualVert != expectedVert)
                        {
                            Console.WriteLine($"Shape ID {shape.ID} vertical alignment mismatch: expected {expectedVert}, actual {actualVert}");
                        }
                    }

                    // Check horizontal alignment for each paragraph
                    if (shape.Paras != null && shape.Paras.Count > 0)
                    {
                        for (int i = 0; i < shape.Paras.Count; i++)
                        {
                            // Ensure the paragraph has a HorzAlign cell
                            if (shape.Paras[i].HorzAlign != null)
                            {
                                HorzAlignValue actualHorz = shape.Paras[i].HorzAlign.Value;
                                if (actualHorz != expectedHorz)
                                {
                                    Console.WriteLine($"Shape ID {shape.ID} paragraph {i} horizontal alignment mismatch: expected {expectedHorz}, actual {actualHorz}");
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}