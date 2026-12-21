using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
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
                // Assume the rectangle is on the first page
                Page page = diagram.Pages[0];

                // Iterate through all shapes on the page to find a rectangle master
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Check if the shape uses the "Rectangle" master
                    if (shape.Master != null && shape.Master.Name == "Rectangle")
                    {
                        // Retrieve current width and height
                        double currentWidth = shape.XForm.Width.Value;
                        double currentHeight = shape.XForm.Height.Value;

                        // Scale width and height by a factor of 2 while preserving aspect ratio
                        shape.XForm.Width.Value = currentWidth * 2.0;
                        shape.XForm.Height.Value = currentHeight * 2.0;

                        // Since we only need to scale one rectangle, exit the loop
                        break;
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}