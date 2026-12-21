using System;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for DXF files
        string outputFolder = "output";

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
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Create a new empty diagram to hold the single shape
                        using (Diagram shapeDiagram = new Diagram())
                        {
                            // Add a new page to the diagram
                            shapeDiagram.Pages.Add(new Page());
                            Page targetPage = shapeDiagram.Pages[0];

                            // Copy the shape into the new diagram
                            targetPage.Shapes.Add(shape);

                            // Build DXF file name using shape ID
                            string dxfFileName = $"shape_{shape.ID}.dxf";
                            string dxfPath = Path.Combine(outputFolder, dxfFileName);

                            // Save the single‑shape diagram as DXF
                            shapeDiagram.Save(dxfPath, SaveFileFormat.Dxf);
                        }
                    }
                }
            }

            // Create a ZIP archive containing all DXF files
            string zipPath = Path.Combine(outputFolder, "shapes.zip");
            using (FileStream zipStream = new FileStream(zipPath, FileMode.Create))
            {
                using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Update))
                {
                    // Add each DXF file to the archive
                    foreach (string dxfFile in Directory.GetFiles(outputFolder, "*.dxf"))
                    {
                        string entryName = Path.GetFileName(dxfFile);
                        archive.CreateEntryFromFile(dxfFile, entryName);
                    }
                }
            }

            Console.WriteLine("DXF extraction and archiving completed successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}