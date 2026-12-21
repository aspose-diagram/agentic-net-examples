using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file, image file, and output PNG file paths
        string inputPath = "input.vsdx";
        string imagePath = "image.png";
        string outputPath = "output.png";

        // Verify that the input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify that the image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page of the diagram
                Page page = diagram.Pages[0];

                // Define image placement (in inches)
                double imgPinX = 2.0;   // lower‑left X
                double imgPinY = 2.0;   // lower‑left Y
                double imgWidth = 4.0;  // image width
                double imgHeight = 3.0; // image height

                // Insert the image as a shape on the page
                using (FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    // AddShape returns the shape ID (long)
                    long imgShapeId = page.AddShape(imgPinX, imgPinY, imgWidth, imgHeight, imgStream);
                    Shape imgShape = page.Shapes.GetShape(imgShapeId);
                    // Send the image to the back so other shapes appear above it
                    imgShape.SendToBack();
                }

                // Calculate triangle vertices positioned just above the image
                double triBaseY = imgPinY + imgHeight + 0.5; // base Y coordinate
                double triApexY = triBaseY + 2.0;            // apex Y coordinate
                double triLeftX = imgPinX;                   // left X coordinate
                double triRightX = imgPinX + imgWidth;       // right X coordinate
                double triMidX = imgPinX + imgWidth / 2.0;   // apex X coordinate (center)

                // Define the triangle points (closed polyline)
                double[] trianglePoints = new double[]
                {
                    triLeftX,  triBaseY,   // left base point
                    triMidX,   triApexY,   // apex point
                    triRightX, triBaseY,   // right base point
                    triLeftX,  triBaseY    // close the shape by returning to the first point
                };

                // Draw the triangle on the page
                page.DrawPolyline(trianglePoints);

                // Save the modified diagram as a PNG image (first page only)
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                saveOptions.PageIndex = 0;
                saveOptions.PageCount = 1;
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}