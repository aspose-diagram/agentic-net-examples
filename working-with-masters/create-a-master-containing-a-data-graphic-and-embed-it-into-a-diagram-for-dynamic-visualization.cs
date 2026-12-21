using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist). Replace with an actual file if needed.
        string inputPath = "input.vsdx";
        // Output Visio file.
        string outputPath = "output.vsdx";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one window; add one if missing.
                if (diagram.Windows.Count == 0)
                {
                    Window w = new Window();
                    w.WindowType = WindowTypeValue.Drawing;
                    w.WindowState = WindowStateValue.Maximized;
                    w.WindowWidth = 1100;
                    w.WindowHeight = 700;
                    diagram.Windows.Add(w);
                }

                // -----------------------------------------------------------------
                // Create a custom master that will act as a data graphic container.
                // -----------------------------------------------------------------
                Master dataGraphicMaster = new Master();

                // Assign a unique numeric ID.
                dataGraphicMaster.ID = diagram.Masters.Count + 1;

                // Set master identification properties.
                dataGraphicMaster.Name = "DataGraphicMaster";
                dataGraphicMaster.UniqueID = Guid.NewGuid();
                dataGraphicMaster.BaseID = Guid.NewGuid();

                // Create a rectangle shape inside the master.
                Shape masterShape = new Shape();
                masterShape.Type = TypeValue.Shape;

                // Define the rectangle size (2 inches width, 1 inch height).
                masterShape.XForm.Width.Value = 2.0;
                masterShape.XForm.Height.Value = 1.0;

                // Set a light blue fill color for visual distinction.
                masterShape.Fill.FillForegnd.Value = "#00B0F0";
                masterShape.Fill.FillPattern.Value = 1; // Solid fill.

                // Add the rectangle shape to the master's shape collection.
                dataGraphicMaster.Shapes.Add(masterShape);

                // Add the new master to the diagram's master collection.
                diagram.Masters.Add(dataGraphicMaster);

                // -------------------------------------------------------------
                // Add an instance of the custom master to the first page.
                // -------------------------------------------------------------
                // Use page index 0 (first page) and place the shape at (5,5).
                long masterInstanceId = diagram.AddShape(5.0, 5.0, dataGraphicMaster.Name, 0);
                Shape masterInstance = diagram.Pages[0].Shapes.GetShape(masterInstanceId);

                // -------------------------------------------------------------
                // Add a custom property (data field) to the master instance.
                // This property can be used by data graphics or formulas.
                // -------------------------------------------------------------
                Prop dataProp = new Prop();
                dataProp.Name = "Score";
                dataProp.Label.Value = "Score";
                dataProp.Value.Val = "75";
                dataProp.Type.Value = TypePropValue.String;
                masterInstance.Props.Add(dataProp);

                // -------------------------------------------------------------
                // Save the modified diagram to the output file.
                // -------------------------------------------------------------
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}