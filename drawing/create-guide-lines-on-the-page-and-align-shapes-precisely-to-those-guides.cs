using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the generated diagram.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            Diagram diagram = new Diagram();

            // Ensure there is at least one window to control guide visibility.
            if (diagram.Windows.Count == 0)
            {
                Window win = new Window();
                win.WindowType = WindowTypeValue.Drawing;
                win.WindowState = WindowStateValue.Restored;
                win.WindowWidth = 800;
                win.WindowHeight = 600;
                diagram.Windows.Add(win);
            }

            // Enable guide visibility in the first window.
            diagram.Windows[0].ShowGuides = BOOL.True;

            // Access the first (default) page.
            Page page = diagram.Pages[0];

            // Define guide positions (in inches).
            double guideX = 5.0; // Vertical guide at X = 5 inches
            double guideY = 3.0; // Horizontal guide at Y = 3 inches

            // Add a vertical guide line shape (thin line).
            long vLineId = page.DrawPolyline(new double[] { guideX, 0.0, guideX, 10.0 });
            Shape vLine = page.Shapes.GetShape(vLineId);
            vLine.Line.LineWeight.Value = 0.02; // Thin line weight

            // Add a horizontal guide line shape (thin line).
            long hLineId = page.DrawPolyline(new double[] { 0.0, guideY, 10.0, guideY });
            Shape hLine = page.Shapes.GetShape(hLineId);
            hLine.Line.LineWeight.Value = 0.02; // Thin line weight

            // Add a rectangle shape that will be aligned to the guides.
            // Use the built‑in "Rectangle" master.
            long rectId = page.AddShape(guideX, guideY, "Rectangle");
            Shape rect = page.Shapes.GetShape(rectId);
            // Set rectangle size.
            rect.XForm.Width.Value = 2.0;
            rect.XForm.Height.Value = 1.0;
            // Align rectangle center to the guide positions.
            rect.XForm.PinX.Value = guideX;
            rect.XForm.PinY.Value = guideY;

            // Save the diagram to VSDX format.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}