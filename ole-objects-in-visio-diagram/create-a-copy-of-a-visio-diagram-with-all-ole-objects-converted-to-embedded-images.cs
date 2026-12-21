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

        try
        {
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Collect IDs of OLE (foreign) shapes to avoid modifying the collection while iterating
                    List<long> oleShapeIds = new List<long>();
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        if (shape.ForeignData != null &&
                            shape.ForeignData.ObjectData != null &&
                            shape.ForeignData.ObjectData.Length > 0)
                        {
                            oleShapeIds.Add(shape.ID);
                        }
                    }

                    // Process each OLE shape
                    foreach (long shapeId in oleShapeIds)
                    {
                        Aspose.Diagram.Shape oleShape = page.Shapes.GetShape(shapeId);

                        // Export the OLE shape to a PNG image in memory
                        using (MemoryStream imgStream = new MemoryStream())
                        {
                            ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                            oleShape.ToImage(imgStream, imgOptions);
                            imgStream.Position = 0;

                            // Write the image to a temporary file for insertion
                            string tempImagePath = Path.Combine(Path.GetTempPath(), $"ole_image_{page.ID}_{oleShape.ID}.png");
                            File.WriteAllBytes(tempImagePath, imgStream.ToArray());

                            // Insert the image as a new shape on the same page
                            using (FileStream fs = new FileStream(tempImagePath, FileMode.Open, FileAccess.Read))
                            {
                                // Use the shape's dimensions for the new image shape
                                double width = oleShape.XForm.Width.Value;
                                double height = oleShape.XForm.Height.Value;
                                double pinX = oleShape.XForm.PinX.Value;
                                double pinY = oleShape.XForm.PinY.Value;

                                long newShapeId = page.AddShape(pinX, pinY, width, height, fs);
                                Aspose.Diagram.Shape newShape = page.Shapes.GetShape(newShapeId);

                                // Preserve the original shape's position and size (already set via AddShape, but ensure exact match)
                                newShape.XForm.PinX.Value = pinX;
                                newShape.XForm.PinY.Value = pinY;
                                newShape.XForm.Width.Value = width;
                                newShape.XForm.Height.Value = height;
                            }

                            // Remove the original OLE shape from the page
                            page.Shapes.Remove(oleShape);

                            // Clean up the temporary image file
                            File.Delete(tempImagePath);
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}