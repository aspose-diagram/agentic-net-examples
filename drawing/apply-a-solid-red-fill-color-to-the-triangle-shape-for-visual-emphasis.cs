using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                Shape targetShape = null;

                // Search for a shape whose master name contains "Triangle"
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Master != null && shape.Master.Name != null &&
                            shape.Master.Name.IndexOf("Triangle", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            targetShape = shape;
                            break;
                        }
                    }
                    if (targetShape != null)
                        break;
                }

                // If no triangle shape was found, fall back to the first shape on the first page
                if (targetShape == null && diagram.Pages.Count > 0)
                {
                    Page firstPage = diagram.Pages[0];
                    foreach (Shape shape in firstPage.Shapes)
                    {
                        targetShape = shape;
                        break; // take the first shape
                    }
                }

                // If still no shape is available, report an error
                if (targetShape == null)
                {
                    Console.Error.WriteLine("No shape found to apply the red fill.");
                    return;
                }

                // Apply a solid red fill to the selected shape
                targetShape.Fill.FillPattern.Value = 1;          // Solid fill pattern
                targetShape.Fill.FillForegnd.Value = "#FF0000"; // Red foreground color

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