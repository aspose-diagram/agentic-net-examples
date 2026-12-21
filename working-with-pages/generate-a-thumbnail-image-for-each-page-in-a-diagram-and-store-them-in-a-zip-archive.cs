using System;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // Output ZIP archive containing thumbnails
        string outputPath = "thumbnails.zip";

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
                // Create the ZIP archive for output
                using (FileStream zipStream = new FileStream(outputPath, FileMode.Create))
                using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
                {
                    // Iterate over each page by index
                    for (int i = 0; i < diagram.Pages.Count; i++)
                    {
                        // Prepare image save options for a single page PNG
                        ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                        imgOptions.PageIndex = i;
                        imgOptions.PageCount = 1;

                        // Export the page to a memory stream
                        using (MemoryStream ms = new MemoryStream())
                        {
                            diagram.Save(ms, imgOptions);
                            ms.Position = 0;

                            // Add the PNG as an entry in the ZIP archive
                            string entryName = $"page_{i + 1}.png";
                            ZipArchiveEntry entry = archive.CreateEntry(entryName);
                            using (Stream entryStream = entry.Open())
                            {
                                ms.CopyTo(entryStream);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}