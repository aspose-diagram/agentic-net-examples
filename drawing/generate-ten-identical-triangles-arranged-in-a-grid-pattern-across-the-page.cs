using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the generated diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page; the default constructor adds one
                Page page = diagram.Pages[0];

                // Set page size to accommodate the grid of triangles
                page.PageSheet.PageProps.PageWidth.Value = 20;   // inches
                page.PageSheet.PageProps.PageHeight.Value = 15;  // inches

                // Define triangle dimensions (in inches)
                double triangleWidth = 2.0;
                double triangleHeight = 2.0;

                // Grid configuration: 2 rows x 5 columns = 10 triangles
                int rows = 2;
                int columns = 5;
                double marginX = 1.0;      // left margin
                double marginY = 1.0;      // top margin
                double horizontalSpacing = 3.0; // space between columns
                double verticalSpacing = 3.0;   // space between rows

                // Loop through grid positions and draw triangles
                for (int row = 0; row < rows; row++)
                {
                    for (int col = 0; col < columns; col++)
                    {
                        // Calculate the origin (bottom‑left corner) of the triangle
                        double originX = marginX + col * horizontalSpacing;
                        double originY = marginY + row * verticalSpacing;

                        // Define the three vertices of the triangle
                        double x1 = originX;
                        double y1 = originY;
                        double x2 = originX + triangleWidth;
                        double y2 = originY;
                        double x3 = originX + triangleWidth / 2.0;
                        double y3 = originY + triangleHeight;

                        // Close the shape by returning to the first point
                        double[] points = new double[]
                        {
                            x1, y1,
                            x2, y2,
                            x3, y3,
                            x1, y1
                        };

                        // Draw the triangle on the page
                        page.DrawPolyline(points);
                    }
                }

                // Save the diagram to a VSDX file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}