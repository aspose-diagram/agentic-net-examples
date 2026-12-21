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

        // Load the Visio diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Calculate the center coordinates of the page
                    double centerX = pageWidth / 2.0;
                    double centerY = pageHeight / 2.0;

                    // Find all pentagon shapes on the current page and align them to the page center
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape has a master and that the master name is "Pentagon"
                        if (shape.Master != null && shape.Master.Name == "Pentagon")
                        {
                            // Align the shape's pin point to the calculated center
                            shape.XForm.PinX.Value = centerX;
                            shape.XForm.PinY.Value = centerY;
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
}