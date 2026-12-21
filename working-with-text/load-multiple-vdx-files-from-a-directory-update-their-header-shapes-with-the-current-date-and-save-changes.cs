using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VDX files.
        string inputFolder = "input";

        // Verify the input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Retrieve all VDX files in the folder.
        string[] vdxFiles = Directory.GetFiles(inputFolder, "*.vdx");

        // Iterate over each VDX file.
        foreach (string filePath in vdxFiles)
        {
            try
            {
                // Load the diagram from the file.
                Diagram diagram = new Diagram(filePath);

                // Update the center header with the current date.
                string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                diagram.HeaderFooter.HeaderCenter = currentDate;

                // Save the modified diagram back to the same file.
                diagram.Save(filePath, SaveFileFormat.Vdx);

                Console.WriteLine($"Header updated for: {Path.GetFileName(filePath)}");
            }
            catch (Exception ex)
            {
                // Report any errors that occur during processing.
                Console.Error.WriteLine($"Error processing '{filePath}': {ex.Message}");
            }
        }
    }
}