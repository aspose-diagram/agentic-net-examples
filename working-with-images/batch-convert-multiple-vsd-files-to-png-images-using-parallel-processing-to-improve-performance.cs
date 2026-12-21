using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSD files
        string inputFolder = "input";
        // Output folder for PNG images
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all VSD files in the input folder
        string[] vsdFiles = Directory.GetFiles(inputFolder, "*.vsd");

        // Process each file in parallel
        Parallel.ForEach(vsdFiles, filePath =>
        {
            try
            {
                // Load the Visio diagram
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Base name without extension for output naming
                    string fileBaseName = Path.GetFileNameWithoutExtension(filePath);

                    // Iterate through each page in the diagram
                    for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                    {
                        try
                        {
                            // Configure PNG export options for the current page
                            ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                            pngOptions.PageIndex = pageIndex;
                            pngOptions.PageCount = 1;

                            // Build output file path
                            string outputFile = outputFolder + "\\" + fileBaseName + "_page" + (pageIndex + 1) + ".png";

                            // Save the page as PNG
                            diagram.Save(outputFile, pngOptions);
                        }
                        catch (Exception exPage)
                        {
                            Console.Error.WriteLine($"Error saving page {pageIndex + 1} of file {filePath}: {exPage.Message}");
                        }
                    }
                }
            }
            catch (Exception exDiagram)
            {
                Console.Error.WriteLine($"Error processing file {filePath}: {exDiagram.Message}");
            }
        });
    }
}