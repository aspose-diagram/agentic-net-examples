using System;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output ZIP archive path
        string outputPath = "output.zip";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Collect Visio files (VSDX format) from the input folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Create a temporary directory for intermediate image files
        string tempFolder = Path.Combine(Path.GetTempPath(), "VisioImages_" + Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Create the ZIP archive for output
            using (FileStream zipStream = new FileStream(outputPath, FileMode.Create))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                // Process each Visio file
                foreach (string visioPath in visioFiles)
                {
                    // Guard against missing file (should not happen after GetFiles, but added for safety)
                    if (!File.Exists(visioPath))
                    {
                        Console.Error.WriteLine($"Visio file does not exist: {visioPath}");
                        continue;
                    }

                    try
                    {
                        // Load the diagram inside a using block
                        using (Diagram diagram = new Diagram(visioPath))
                        {
                            int pageIndex = 0;
                            // Iterate through pages
                            foreach (Page page in diagram.Pages)
                            {
                                pageIndex++;

                                // Iterate through shapes on the page
                                foreach (Shape shape in page.Shapes)
                                {
                                    // Skip deleted shapes
                                    if (shape.Del == BOOL.True)
                                        continue;

                                    // Prepare image file name: <visioFileName>_Page<pageIndex>_Shape<shapeId>.png
                                    string visioFileName = Path.GetFileNameWithoutExtension(visioPath);
                                    string imageFileName = $"{visioFileName}_Page{pageIndex}_Shape{shape.ID}.png";
                                    string imagePath = Path.Combine(tempFolder, imageFileName);

                                    try
                                    {
                                        // Export shape to PNG image
                                        ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                                        shape.ToImage(imagePath, imgOptions);

                                        // Add the image file to the ZIP archive
                                        ZipArchiveEntry entry = archive.CreateEntry(imageFileName, CompressionLevel.Optimal);
                                        using (Stream entryStream = entry.Open())
                                        using (FileStream imgFileStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                                        {
                                            imgFileStream.CopyTo(entryStream);
                                        }

                                        // Delete the temporary image file
                                        File.Delete(imagePath);
                                    }
                                    catch (Exception exShape)
                                    {
                                        Console.Error.WriteLine($"Error exporting shape ID {shape.ID} from file {visioPath}: {exShape.Message}");
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception exDiagram)
                    {
                        Console.Error.WriteLine($"Error processing Visio file {visioPath}: {exDiagram.Message}");
                    }
                }
            }
        }
        catch (Exception exZip)
        {
            Console.Error.WriteLine($"Error creating ZIP archive: {exZip.Message}");
        }
        finally
        {
            // Clean up temporary folder if it still exists
            if (Directory.Exists(tempFolder))
            {
                try
                {
                    Directory.Delete(tempFolder, true);
                }
                catch
                {
                    // Suppress any cleanup errors
                }
            }
        }
    }
}