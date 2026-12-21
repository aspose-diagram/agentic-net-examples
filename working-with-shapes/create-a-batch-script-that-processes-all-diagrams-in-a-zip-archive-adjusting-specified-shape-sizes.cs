using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input zip archive containing diagram files
        string zipPath = "diagrams.zip";
        // Output folder for processed diagrams
        string outputFolder = "output";

        // Guard: ensure the zip file exists
        if (!File.Exists(zipPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {zipPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Define target shape dimensions (in inches)
        double targetWidth = 2.0;
        double targetHeight = 1.0;

        // Supported diagram extensions and corresponding SaveFileFormat values
        var formatMap = new Dictionary<string, SaveFileFormat>(StringComparer.OrdinalIgnoreCase)
        {
            { ".vsdx", SaveFileFormat.Vsdx },
            { ".vsd", SaveFileFormat.Vsd },
            { ".vssx", SaveFileFormat.Vssx },
            { ".vss", SaveFileFormat.Vss },
            { ".vstx", SaveFileFormat.Vstx },
            { ".vst", SaveFileFormat.Vst },
            { ".vdx", SaveFileFormat.Vdx },
            { ".vsx", SaveFileFormat.Vsx },
            { ".vtx", SaveFileFormat.Vtx }
        };

        try
        {
            // Open the zip archive for reading
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    // Process only files with supported diagram extensions
                    string ext = Path.GetExtension(entry.Name);
                    if (!formatMap.ContainsKey(ext))
                        continue;

                    // Read the entry into a memory stream
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (Stream entryStream = entry.Open())
                        {
                            entryStream.CopyTo(ms);
                        }
                        ms.Position = 0;

                        // Load the diagram from the memory stream
                        using (Diagram diagram = new Diagram(ms))
                        {
                            // Iterate through all pages
                            foreach (Page page in diagram.Pages)
                            {
                                // Iterate through all shapes on the page
                                foreach (Shape shape in page.Shapes)
                                {
                                    // Skip logically deleted shapes
                                    if (shape.Del == BOOL.True)
                                        continue;

                                    // Adjust shape width and height
                                    shape.XForm.Width.Value = targetWidth;
                                    shape.XForm.Height.Value = targetHeight;
                                }
                            }

                            // Determine the save format based on the original extension
                            SaveFileFormat saveFormat = formatMap[ext];

                            // Build the output file path
                            string outputPath = Path.Combine(outputFolder, entry.Name);

                            // Save the modified diagram
                            diagram.Save(outputPath, saveFormat);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}