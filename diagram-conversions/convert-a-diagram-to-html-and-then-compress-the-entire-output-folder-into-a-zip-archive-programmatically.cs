using System;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Output folder for HTML files
        string outputFolder = "output";

        // Path for the main HTML file
        string outputHtmlPath = Path.Combine(outputFolder, "output.html");

        // Path for the ZIP archive
        string zipPath = "output.zip";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML export options
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Export the diagram to HTML (resources will be placed in the same folder)
                diagram.Save(outputHtmlPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML conversion: {ex.Message}");
            return;
        }

        try
        {
            // Compress the entire output folder into a ZIP archive
            if (File.Exists(zipPath))
            {
                // Overwrite existing ZIP if present
                File.Delete(zipPath);
            }
            ZipFile.CreateFromDirectory(outputFolder, zipPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during ZIP compression: {ex.Message}");
            return;
        }

        Console.WriteLine("Diagram successfully converted to HTML and compressed into ZIP.");
    }
}