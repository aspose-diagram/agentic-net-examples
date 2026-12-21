using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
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
                // Ensure there is at least one window
                if (diagram.Windows.Count > 0)
                {
                    // Retrieve the first window
                    Window window = diagram.Windows[0];

                    // Set ShowRulers to true
                    window.ShowRulers = BOOL.True;

                    // Set ShowPageBreaks to false
                    window.ShowPageBreaks = BOOL.False;
                }
                else
                {
                    Console.Error.WriteLine("No windows found in the diagram.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}