using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least two pages
                if (diagram.Pages.Count < 2)
                {
                    Console.Error.WriteLine("The diagram does not contain a second page.");
                    return;
                }

                // Ensure there is at least one window; if none, add a default window
                if (diagram.Windows.Count == 0)
                {
                    Window defaultWindow = new Window
                    {
                        WindowType = WindowTypeValue.Drawing,
                        WindowState = WindowStateValue.Restored,
                        WindowWidth = 800,
                        WindowHeight = 600
                    };
                    diagram.Windows.Add(defaultWindow);
                }

                // Attempt to set grid visibility for the window associated with page two
                // If a second window exists, use it; otherwise, apply to the first window
                if (diagram.Windows.Count > 1)
                {
                    diagram.Windows[1].ShowGrid = BOOL.True;
                }
                else
                {
                    diagram.Windows[0].ShowGrid = BOOL.True;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}