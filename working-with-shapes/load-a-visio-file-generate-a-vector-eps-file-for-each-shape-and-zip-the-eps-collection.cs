using System;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Folder where individual vector files will be saved
        string outputFolder = "output";
        // Path for the final zip archive
        string zipPath = Path.Combine(outputFolder, "shapes.zip");

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Build a file name for the shape's vector export
                    string shapeFileName = $"shape_{shape.ID}.emf";
                    string shapeFilePath = Path.Combine(outputFolder, shapeFileName);

                    try
                    {
                        // Export the shape to a vector EMF file (EPS not supported; EMF used as substitute)
                        shape.ToImage(shapeFilePath, new ImageSaveOptions(SaveFileFormat.Emf));
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to export shape ID {shape.ID}: {ex.Message}");
                    }
                }
            }

            // Create a zip archive containing all exported vector files
            try
            {
                // If a zip already exists, delete it to avoid exceptions
                if (File.Exists(zipPath))
                {
                    File.Delete(zipPath);
                }

                ZipFile.CreateFromDirectory(outputFolder, zipPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to create zip archive: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}