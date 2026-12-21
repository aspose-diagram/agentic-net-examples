using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Process each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Simple collision resolution: shift overlapping shapes to the right
                    const double margin = 0.5; // extra space between shapes

                    // Iterate over shapes pairwise
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shapeA = page.Shapes[i];
                        // Skip hidden or zero‑size shapes
                        if (shapeA.XForm == null) continue;
                        double aLeft = shapeA.XForm.PinX.Value - shapeA.XForm.Width.Value / 2.0;
                        double aRight = shapeA.XForm.PinX.Value + shapeA.XForm.Width.Value / 2.0;
                        double aTop = shapeA.XForm.PinY.Value + shapeA.XForm.Height.Value / 2.0;
                        double aBottom = shapeA.XForm.PinY.Value - shapeA.XForm.Height.Value / 2.0;

                        for (int j = i + 1; j < page.Shapes.Count; j++)
                        {
                            Shape shapeB = page.Shapes[j];
                            if (shapeB.XForm == null) continue;

                            double bLeft = shapeB.XForm.PinX.Value - shapeB.XForm.Width.Value / 2.0;
                            double bRight = shapeB.XForm.PinX.Value + shapeB.XForm.Width.Value / 2.0;
                            double bTop = shapeB.XForm.PinY.Value + shapeB.XForm.Height.Value / 2.0;
                            double bBottom = shapeB.XForm.PinY.Value - shapeB.XForm.Height.Value / 2.0;

                            // Check for rectangle overlap
                            bool overlap = aLeft < bRight && aRight > bLeft && aBottom < bTop && aTop > bBottom;
                            if (overlap)
                            {
                                // Move shapeB to the right just enough to eliminate overlap
                                double shift = (aRight - bLeft) + margin;
                                shapeB.XForm.PinX.Value += shift;

                                // Recalculate B's bounds after moving
                                bLeft += shift;
                                bRight += shift;
                            }
                        }
                    }
                }

                // Save the adjusted diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}