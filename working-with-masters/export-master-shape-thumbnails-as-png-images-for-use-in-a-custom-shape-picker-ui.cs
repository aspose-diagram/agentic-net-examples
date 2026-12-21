using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input stencil file containing masters.
        string inputPath = "input.vssx";
        // Output folder for generated PNG thumbnails.
        string outputFolder = "output";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the stencil (or Visio file) containing masters.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each master in the stencil.
            foreach (Master master in diagram.Masters)
            {
                // Retrieve the thumbnail icon bytes.
                byte[]? iconData = master.Icon;

                // Skip if no icon is available.
                if (iconData == null || iconData.Length == 0)
                {
                    continue;
                }

                // Build a safe file name for the thumbnail.
                string safeName = master.Name.Replace(Path.GetInvalidFileNameChars(), '_');
                string outputPath = Path.Combine(outputFolder, $"{safeName}_thumb.png");

                // Write the PNG thumbnail to disk.
                File.WriteAllBytes(outputPath, iconData);
                Console.WriteLine($"Exported thumbnail for master '{master.Name}' to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}

// Extension method to replace invalid filename characters.
static class StringExtensions
{
    public static string Replace(this string str, char[] chars, char replacement)
    {
        foreach (char c in chars)
        {
            str = str.Replace(c, replacement);
        }
        return str;
    }
}