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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the desired column width in inches
            double columnWidth = 2.0;

            // Process each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Retrieve the page width (in inches)
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;

                // Compute how many columns fit into the page width
                int columnCount = (int)Math.Floor(pageWidth / columnWidth);
                if (columnCount < 1)
                    columnCount = 1; // Ensure at least one column

                // Arrange shapes in a grid based on the column count
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Calculate row and column indices for the current shape
                    int row = i / columnCount;
                    int col = i % columnCount;

                    // Compute new position: center of each grid cell
                    double newPinX = (col + 0.5) * columnWidth;
                    double newPinY = (row + 0.5) * columnWidth;

                    // Apply the new position to the shape
                    shape.XForm.PinX.Value = newPinX;
                    shape.XForm.PinY.Value = newPinY;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}