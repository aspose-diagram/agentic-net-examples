using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input CSV containing lane definitions (e.g., "Lane 1,Red")
        string csvPath = "lanes.csv";
        // Output Visio diagram file
        string outputPath = "output.vsdx";

        // Verify the CSV file exists
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {csvPath}");
            return;
        }

        try
        {
            // Read lane definitions from CSV
            string[] csvLines = File.ReadAllLines(csvPath);
            var laneNames = new System.Collections.Generic.List<string>();
            foreach (string line in csvLines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Expecting at least one column: lane name
                string[] parts = line.Split(',');
                string laneName = parts[0].Trim();
                if (!string.IsNullOrEmpty(laneName))
                    laneNames.Add(laneName);
            }

            // Create a new empty diagram
            using (Diagram diagram = new Diagram())
            {
                // Ensure the diagram has a window (required for many operations)
                if (diagram.Windows.Count == 0)
                {
                    Window w = new Window();
                    w.WindowType = WindowTypeValue.Drawing;
                    w.WindowState = WindowStateValue.Maximized;
                    w.WindowWidth = 1100;
                    w.WindowHeight = 700;
                    diagram.Windows.Add(w);
                }

                // Add a new page to the diagram
                Page page = new Page();
                diagram.Pages.Add(page);

                // Define basic layout parameters
                double laneHeight = 2.0; // inches
                double laneWidth = 10.0; // inches
                double startX = 1.0; // left margin (inches)
                double startY = 1.0; // top margin (inches)

                // Adjust page size based on number of lanes
                page.PageSheet.PageProps.PageWidth.Value = laneWidth + 2 * startX;
                page.PageSheet.PageProps.PageHeight.Value = laneHeight * laneNames.Count + 2 * startY;

                // Iterate over lane definitions and create rectangles with text
                for (int i = 0; i < laneNames.Count; i++)
                {
                    double pinX = startX + laneWidth / 2.0;
                    double pinY = startY + laneHeight * i + laneHeight / 2.0;

                    // Draw rectangle representing the lane
                    long shapeId = page.DrawRectangle(pinX, pinY, laneWidth, laneHeight);
                    Shape laneShape = page.Shapes.GetShape(shapeId);

                    // Clear any existing text and add lane name
                    laneShape.Text.Value.Clear();
                    laneShape.Text.Value.Add(new Txt(laneNames[i]));

                    // Optional: set shape fill color (default white, can be customized)
                    // laneShape.FillForegnd.Value = 0xFFFFFF; // white (if needed)
                }

                // Save the diagram to VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}