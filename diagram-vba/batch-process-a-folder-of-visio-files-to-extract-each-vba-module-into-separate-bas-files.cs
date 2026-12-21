using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder where extracted VBA modules will be saved
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all files in the input folder
        string[] files = Directory.GetFiles(inputFolder);

        // Process each Visio file
        foreach (string filePath in files)
        {
            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(filePath);

                // Check if the diagram contains a VBA project
                if (diagram.VbaProject == null)
                {
                    Console.WriteLine($"No VBA project found in: {Path.GetFileName(filePath)}");
                    continue;
                }

                // Iterate through each VBA module
                foreach (VbaModule module in diagram.VbaProject.Modules)
                {
                    // Build a unique file name for the module
                    string baseName = Path.GetFileNameWithoutExtension(filePath);
                    string moduleFileName = $"{baseName}_{module.Name}.bas";
                    string modulePath = Path.Combine(outputFolder, moduleFileName);

                    // Write the module code to a .bas file (handle possible null)
                    string code = module.Codes ?? string.Empty;
                    File.WriteAllText(modulePath, code);
                    Console.WriteLine($"Extracted module '{module.Name}' to: {moduleFileName}");
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur while processing a file
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}