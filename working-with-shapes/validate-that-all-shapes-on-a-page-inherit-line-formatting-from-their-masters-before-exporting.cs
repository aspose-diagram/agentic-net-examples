using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file after validation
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
                bool allShapesValid = true;

                // Iterate through each page in the diagram
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Process only shapes that have an associated master
                        if (shape.Master != null && shape.Master.Shapes.Count > 0)
                        {
                            // Get the first shape from the master (representative line formatting)
                            Aspose.Diagram.Shape masterShape = shape.Master.Shapes[0];

                            // Retrieve inherited line formatting from the shape
                            Aspose.Diagram.Line inheritLine = shape.InheritLine;

                            // Validate line color inheritance
                            if (inheritLine.LineColor.Value != masterShape.Line.LineColor.Value)
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} does not inherit line color from its master.");
                                allShapesValid = false;
                            }

                            // Validate line weight inheritance
                            if (inheritLine.LineWeight.Value != masterShape.Line.LineWeight.Value)
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} does not inherit line weight from its master.");
                                allShapesValid = false;
                            }

                            // Validate begin arrow inheritance
                            if (inheritLine.BeginArrow.Value != masterShape.Line.BeginArrow.Value)
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} does not inherit begin arrow from its master.");
                                allShapesValid = false;
                            }

                            // Validate end arrow inheritance
                            if (inheritLine.EndArrow.Value != masterShape.Line.EndArrow.Value)
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} does not inherit end arrow from its master.");
                                allShapesValid = false;
                            }

                            // Validate line pattern inheritance
                            if (inheritLine.LinePattern.Value != masterShape.Line.LinePattern.Value)
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} does not inherit line pattern from its master.");
                                allShapesValid = false;
                            }
                        }
                    }
                }

                // If all shapes inherit line formatting correctly, export the diagram
                if (allShapesValid)
                {
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                    Console.WriteLine($"Diagram saved successfully to {outputPath}");
                }
                else
                {
                    Console.Error.WriteLine("Validation failed: not all shapes inherit line formatting from their masters. Export aborted.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}