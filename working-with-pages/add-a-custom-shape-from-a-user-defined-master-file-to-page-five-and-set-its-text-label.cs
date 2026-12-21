using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths and parameters.
        string inputPath = "input.vsdx";
        string masterPath = "custom_master.vssx";
        string masterName = "MyCustomMaster";
        string outputPath = "output.vsdx";

        // Verify input diagram exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify master file exists.
        if (!File.Exists(masterPath))
        {
            Console.Error.WriteLine($"Master file does not exist: {masterPath}");
            return;
        }

        try
        {
            // Load the existing diagram.
            Diagram diagram = new Diagram(inputPath);

            // Add the custom master from the user‑defined master file.
            diagram.AddMaster(masterPath, masterName);

            // Ensure the diagram has at least five pages.
            while (diagram.Pages.Count < 5)
            {
                diagram.Pages.Add(new Page());
            }

            // Get the fifth page (index 4).
            Page pageFive = diagram.Pages[4];

            // Define shape position.
            double pinX = 2.0;
            double pinY = 2.0;

            // Add the shape using the custom master.
            long shapeId = pageFive.AddShape(pinX, pinY, masterName, false);

            // Retrieve the newly added shape.
            Shape shape = pageFive.Shapes.GetShape(shapeId);

            // Set the shape's text label.
            shape.Text.Value.Clear();
            shape.Text.Value.Add(new Txt("Custom Shape Label"));

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}