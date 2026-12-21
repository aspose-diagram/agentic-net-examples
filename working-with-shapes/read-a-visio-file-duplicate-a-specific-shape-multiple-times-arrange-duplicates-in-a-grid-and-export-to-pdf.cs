using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PDF file path
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Use the first page (or active page) for operations
            Page page = diagram.Pages[0];

            // Name of the shape to duplicate
            string targetShapeName = "TargetShape";

            // Locate the target shape by its NameU
            Shape targetShape = null;
            for (int i = 0; i < page.Shapes.Count; i++)
            {
                Shape shp = page.Shapes[i];
                if (shp.NameU == targetShapeName)
                {
                    targetShape = shp;
                    break;
                }
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine($"Shape with NameU '{targetShapeName}' not found.");
                return;
            }

            // Retrieve master name to create identical shapes
            string masterName = targetShape.Master?.Name;
            if (string.IsNullOrEmpty(masterName))
            {
                Console.Error.WriteLine("Target shape does not have an associated master.");
                return;
            }

            // Original shape dimensions and position
            double origWidth = targetShape.XForm.Width.Value;
            double origHeight = targetShape.XForm.Height.Value;
            double basePinX = targetShape.XForm.PinX.Value;
            double basePinY = targetShape.XForm.PinY.Value;

            // Grid configuration
            int rows = 3;               // number of rows
            int cols = 3;               // number of columns
            double hSpacing = 0.5;      // horizontal spacing in inches
            double vSpacing = 0.5;      // vertical spacing in inches

            // Create duplicates arranged in a grid
            for (int index = 0; index < rows * cols; index++)
            {
                int row = index / cols;
                int col = index % cols;

                double newPinX = basePinX + col * (origWidth + hSpacing);
                double newPinY = basePinY + row * (origHeight + vSpacing);

                // Add a new shape using the same master, size, and position
                long newShapeId = page.AddShape(newPinX, newPinY, origWidth, origHeight, masterName, false);
                // Retrieve the shape instance (optional, e.g., for further customization)
                Shape newShape = page.Shapes.GetShape(newShapeId);
                // Example: ensure the shape is not marked for deletion
                if (newShape.Del == BOOL.True)
                {
                    newShape.Del = BOOL.False;
                }
            }

            // Prepare PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            // Optional: set a default font in case the diagram uses missing fonts
            pdfOptions.DefaultFont = "Arial";

            // Export the diagram to PDF
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}