using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        // Output log file path
        string outputPath = "log.txt";

        // Verify input files exist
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
            // Load the first diagram
            Diagram diagram1 = new Diagram(inputPath);
            // Load the second diagram
            Diagram diagram2 = new Diagram(secondPath);

            // Retrieve left header text from both diagrams
            string header1 = diagram1.HeaderFooter.HeaderLeft ?? string.Empty;
            string header2 = diagram2.HeaderFooter.HeaderLeft ?? string.Empty;

            // Compare the header texts and write differences to the log file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                if (header1 != header2)
                {
                    writer.WriteLine("Left header texts differ between the diagrams.");
                    writer.WriteLine($"Diagram 1 ({inputPath}) HeaderLeft: \"{header1}\"");
                    writer.WriteLine($"Diagram 2 ({secondPath}) HeaderLeft: \"{header2}\"");
                }
                else
                {
                    writer.WriteLine("Left header texts are identical in both diagrams.");
                    writer.WriteLine($"HeaderLeft: \"{header1}\"");
                }
            }
        }
        catch (Exception ex)
        {
            // Log any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}