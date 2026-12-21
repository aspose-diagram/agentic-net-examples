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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool triangleFound = false;

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];

                        // Check if the shape uses a master named "Triangle"
                        if (shape.Master != null && shape.Master.Name == "Triangle")
                        {
                            // Set solid fill pattern
                            shape.Fill.FillPattern.Value = 1;
                            // Set fill foreground color to blue
                            shape.Fill.FillForegnd.Value = "#0000FF";

                            triangleFound = true;
                            // Assuming only one triangle needs to be changed; break out of loops
                            break;
                        }
                    }

                    if (triangleFound)
                        break;
                }

                if (!triangleFound)
                {
                    Console.Error.WriteLine("Triangle shape not found in the diagram.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}