using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define the output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            using (Diagram diagram = new Diagram())
            {
                // Get the active page where the shape will be added.
                Page page = diagram.ActivePage;

                // Add a rectangle shape to the page. The master name "Rectangle" is a built‑in Visio master.
                // The isCalculate flag is set to false because we will define geometry manually.
                long shapeId = page.AddShape(2.0, 2.0, "Rectangle", false);

                // Retrieve the newly added shape by its ID.
                Shape shape = page.Shapes.GetShape(shapeId);

                // Ensure the shape has at least one geometry section.
                if (shape.Geoms.Count == 0)
                {
                    // If no geometry exists, add a default geometry section.
                    shape.Geoms.Add(new Geom());
                }

                // Access the first geometry section (cast required by the API).
                Geom geometry = (Geom)shape.Geoms[0];

                // Clear any existing geometry rows.
                geometry.CoordinateCol.Clear();

                // ------------------------------------------------------------
                // Define geometry vertices using ShapeSheet formulas that depend
                // on the shape's Width and Height cells. The formulas are set as
                // strings; Visio will evaluate them at runtime.
                // ------------------------------------------------------------

                // MoveTo (starting point) at (0,0) relative to the shape.
                MoveTo moveTo = new MoveTo();
                moveTo.X.Value = 0.0;
                moveTo.Y.Value = 0.0;
                geometry.CoordinateCol.Add(moveTo);

                // LineTo top‑right corner: (Width,0)
                LineTo lineTopRight = new LineTo();
                lineTopRight.X.Ufe.F = "Width";   // Formula referencing the shape's Width.
                lineTopRight.Y.Value = 0.0;
                geometry.CoordinateCol.Add(lineTopRight);

                // LineTo bottom‑right corner: (Width,Height)
                LineTo lineBottomRight = new LineTo();
                lineBottomRight.X.Ufe.F = "Width";   // Formula referencing the shape's Width.
                lineBottomRight.Y.Ufe.F = "Height"; // Formula referencing the shape's Height.
                geometry.CoordinateCol.Add(lineBottomRight);

                // LineTo bottom‑left corner: (0,Height)
                LineTo lineBottomLeft = new LineTo();
                lineBottomLeft.X.Value = 0.0;
                lineBottomLeft.Y.Ufe.F = "Height"; // Formula referencing the shape's Height.
                geometry.CoordinateCol.Add(lineBottomLeft);

                // Close the shape back to the origin.
                LineTo lineClose = new LineTo();
                lineClose.X.Value = 0.0;
                lineClose.Y.Value = 0.0;
                geometry.CoordinateCol.Add(lineClose);

                // Refresh the shape so that the new geometry is applied.
                shape.RefreshData();

                // Save the diagram to the specified output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}