using System;
using System.IO;
using System.Collections.Generic;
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

        // Load the Visio diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Offset (in inches) to apply when overlapping shapes are found
                const double offset = 0.5;

                // Process each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Gather active (non-deleted) shapes into a list for indexed access
                    List<Shape> shapes = new List<Shape>();
                    foreach (Shape s in page.Shapes)
                    {
                        if (s.Del == BOOL.False) // skip logically deleted shapes
                        {
                            shapes.Add(s);
                        }
                    }

                    // Compare each pair of shapes for overlap
                    for (int i = 0; i < shapes.Count; i++)
                    {
                        Shape shapeA = shapes[i];

                        // Bounding box of shape A
                        double aLeft = shapeA.XForm.PinX.Value - shapeA.XForm.Width.Value / 2.0;
                        double aRight = shapeA.XForm.PinX.Value + shapeA.XForm.Width.Value / 2.0;
                        double aTop = shapeA.XForm.PinY.Value + shapeA.XForm.Height.Value / 2.0;
                        double aBottom = shapeA.XForm.PinY.Value - shapeA.XForm.Height.Value / 2.0;

                        for (int j = i + 1; j < shapes.Count; j++)
                        {
                            Shape shapeB = shapes[j];

                            // Bounding box of shape B
                            double bLeft = shapeB.XForm.PinX.Value - shapeB.XForm.Width.Value / 2.0;
                            double bRight = shapeB.XForm.PinX.Value + shapeB.XForm.Width.Value / 2.0;
                            double bTop = shapeB.XForm.PinY.Value + shapeB.XForm.Height.Value / 2.0;
                            double bBottom = shapeB.XForm.PinY.Value - shapeB.XForm.Height.Value / 2.0;

                            // Check for rectangle overlap
                            bool overlap = aLeft < bRight && aRight > bLeft && aBottom < bTop && aTop > bBottom;

                            if (overlap)
                            {
                                // Move shape B upward to resolve overlap
                                shapeB.XForm.PinY.Value = shapeB.XForm.PinY.Value + offset;

                                // Update B's bounding values for subsequent checks
                                bTop = shapeB.XForm.PinY.Value + shapeB.XForm.Height.Value / 2.0;
                                bBottom = shapeB.XForm.PinY.Value - shapeB.XForm.Height.Value / 2.0;
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}