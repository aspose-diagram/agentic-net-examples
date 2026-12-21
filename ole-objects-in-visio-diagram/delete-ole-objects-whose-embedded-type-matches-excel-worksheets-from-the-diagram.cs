using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing OLE objects.
        string inputPath = "input.vsdx";
        // Output Visio file after removing Excel OLE objects.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram.
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Collect IDs of shapes that should be removed.
                    List<long> shapesToRemove = new List<long>();

                    // Examine each shape on the current page.
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes.
                        if (shape.Del != BOOL.False)
                            continue;

                        // Ensure the shape has foreign (OLE) data.
                        if (shape.ForeignData == null)
                            continue;

                        // Ensure there is embedded object data.
                        if (shape.ForeignData.ObjectData == null || shape.ForeignData.ObjectData.Length == 0)
                            continue;

                        // Get the source name of the embedded object (e.g., file name or application name).
                        string sourceName = shape.ForeignData.ObjectSourceFullName;
                        if (string.IsNullOrEmpty(sourceName))
                            continue;

                        // Determine if the OLE object is an Excel worksheet based on its file extension.
                        string lowerSource = sourceName.ToLowerInvariant();
                        bool isExcel = lowerSource.EndsWith(".xls") ||
                                       lowerSource.EndsWith(".xlsx") ||
                                       lowerSource.EndsWith(".xlsm");

                        if (isExcel)
                        {
                            // Mark this shape for removal.
                            shapesToRemove.Add(shape.ID);
                        }
                    }

                    // Remove the identified shapes from the page.
                    foreach (long shapeId in shapesToRemove)
                    {
                        Aspose.Diagram.Shape shape = page.Shapes.GetShape(shapeId);
                        if (shape != null)
                        {
                            page.Shapes.Remove(shape);
                        }
                    }
                }

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}