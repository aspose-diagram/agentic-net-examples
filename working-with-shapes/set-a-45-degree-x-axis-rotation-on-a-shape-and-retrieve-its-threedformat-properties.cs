using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

            // Ensure there is at least one page and one shape
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            Page page = diagram.Pages[0];
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The first page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the page
            Shape shape = page.Shapes[0];

            // Set a 45-degree rotation around the X‑axis
            shape.ThreeDFormat.RotationXAngle.Value = 45.0;

            // Retrieve and display ThreeDFormat properties
            Console.WriteLine("ThreeDFormat properties after setting X‑axis rotation:");
            Console.WriteLine($"RotationXAngle: {shape.ThreeDFormat.RotationXAngle.Value}");
            Console.WriteLine($"RotationYAngle: {shape.ThreeDFormat.RotationYAngle.Value}");
            Console.WriteLine($"RotationZAngle: {shape.ThreeDFormat.RotationZAngle.Value}");
            Console.WriteLine($"RotationType: {shape.ThreeDFormat.RotationType.Value}");
            Console.WriteLine($"Perspective: {shape.ThreeDFormat.Perspective.Value}");
            Console.WriteLine($"DistanceFromGround: {shape.ThreeDFormat.DistanceFromGround.Value}");
            Console.WriteLine($"KeepTextFlat: {shape.ThreeDFormat.KeepTextFlat.Value}");

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}