using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Get all Visio files in the folder (VSDX format)
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string filePath in visioFiles)
        {
            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(filePath);

                // Ensure the diagram has at least one window
                if (diagram.Windows.Count == 0)
                {
                    Console.Error.WriteLine($"No windows found in diagram: {filePath}");
                    continue;
                }

                // Toggle ShowRulers for each window
                foreach (Window window in diagram.Windows)
                {
                    if (window.ShowRulers == BOOL.True)
                        window.ShowRulers = BOOL.False;
                    else
                        window.ShowRulers = BOOL.True;
                }

                // Save the modified diagram, overwriting the original file
                diagram.Save(filePath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}