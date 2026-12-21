using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for exported PNG images
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string diagramPath in diagramFiles)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(diagramPath))
                {
                    int pageIndex = 0;
                    // Iterate through each page
                    foreach (Page page in diagram.Pages)
                    {
                        pageIndex++;
                        // Iterate through each shape on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Build a unique output file name for the shape
                            string shapeFileName = $"{Path.GetFileNameWithoutExtension(diagramPath)}_page{pageIndex}_shape{shape.ID}.png";
                            string shapeOutputPath = Path.Combine(outputFolder, shapeFileName);

                            try
                            {
                                // Export the shape to a high‑resolution PNG
                                ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png)
                                {
                                    // Set DPI resolution (300 DPI)
                                    Resolution = 300f
                                };
                                shape.ToImage(shapeOutputPath, pngOptions);
                            }
                            catch (Exception exShape)
                            {
                                Console.Error.WriteLine($"Error exporting shape ID {shape.ID} from page {pageIndex} of '{diagramPath}': {exShape.Message}");
                            }
                        }
                    }
                }
            }
            catch (Exception exDiagram)
            {
                Console.Error.WriteLine($"Error processing diagram '{diagramPath}': {exDiagram.Message}");
            }
        }
    }
}