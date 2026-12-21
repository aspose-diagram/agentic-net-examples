using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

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
                bool hasShape = false;

                // Iterate through pages to check for at least one shape
                foreach (Page page in diagram.Pages)
                {
                    if (page.Shapes != null && page.Shapes.Count > 0)
                    {
                        hasShape = true;
                        break;
                    }
                }

                // If no shapes were found, report and stop processing
                if (!hasShape)
                {
                    Console.Error.WriteLine("The diagram does not contain any shapes.");
                    return;
                }

                // Proceed with further processing (example: save unchanged diagram)
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}