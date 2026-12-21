using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio files
        string inputPath = "input.vsd";
        string secondPath = "second.vsdx";
        // Output combined Visio file
        string outputPath = "output.vsdx";

        // Verify that input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the first diagram (the one whose page order will be preserved)
            using (Diagram diagram1 = new Diagram(inputPath))
            {
                // Load the second diagram to be combined
                using (Diagram diagram2 = new Diagram(secondPath))
                {
                    // Combine the second diagram into the first one
                    diagram1.Combine(diagram2);
                }

                // Save the combined diagram preserving the original page order
                diagram1.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram combination: {ex.Message}");
        }
    }
}