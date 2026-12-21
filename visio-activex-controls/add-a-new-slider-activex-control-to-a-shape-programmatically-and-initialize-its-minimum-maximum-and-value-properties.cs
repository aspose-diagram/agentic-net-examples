using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page (index 0)
                Page page = diagram.Pages[0];

                // Insert a SpinButton ActiveX control (used as a slider substitute)
                // Parameters: control type, X position, Y position, width, height
                long controlShapeId = page.AddActiveXControl(ControlType.SpinButton, 2.0, 2.0, 1.5, 0.5);

                // Retrieve the shape that hosts the ActiveX control
                Shape controlShape = page.Shapes.GetShape(controlShapeId);

                // Cast the generic ActiveXControl to the specific SpinButton control
                SpinButtonActiveXControl spinCtrl = (SpinButtonActiveXControl)controlShape.ActiveXControl;

                // Set the current value of the spin button (acts as the slider value)
                spinCtrl.Position = 50; // Example value

                // NOTE: Minimum and Maximum properties are not exposed by the SpinButtonActiveXControl API.
                // If needed, they can be simulated via linked cells or external logic, but are omitted here.

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}