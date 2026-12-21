using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one window; add one if none exist.
            if (diagram.Windows.Count == 0)
            {
                Window newWindow = new Window();
                newWindow.WindowType = WindowTypeValue.Drawing;
                newWindow.WindowState = WindowStateValue.Restored;
                newWindow.WindowWidth = 800;
                newWindow.WindowHeight = 600;
                diagram.Windows.Add(newWindow);
            }

            // Get the first window to manipulate.
            Window window = diagram.Windows[0];

            // Randomly flip ShowGrid and ShowGuides flags multiple times.
            Random rnd = new Random();
            int iterations = 20;
            for (int i = 0; i < iterations; i++)
            {
                // Randomly assign BOOL.True or BOOL.False.
                window.ShowGrid = rnd.Next(2) == 0 ? BOOL.True : BOOL.False;
                window.ShowGuides = rnd.Next(2) == 0 ? BOOL.True : BOOL.False;

                // Output the current state for verification.
                Console.WriteLine($"Iteration {i + 1}: ShowGrid={window.ShowGrid}, ShowGuides={window.ShowGuides}");
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}