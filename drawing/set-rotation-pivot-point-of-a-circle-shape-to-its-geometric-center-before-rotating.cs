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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Identify a circle shape (ellipse master) – adjust condition as needed
                    if (shape.Master != null && shape.Master.Name == "Ellipse")
                    {
                        // Set the local pin (pivot) to the geometric center
                        shape.XForm.LocPinX.Ufe.F = "Width*0.5";
                        shape.XForm.LocPinY.Ufe.F = "Height*0.5";

                        // Rotate the shape 45 degrees around the new pivot
                        shape.XForm.Angle.Value = 45.0;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}