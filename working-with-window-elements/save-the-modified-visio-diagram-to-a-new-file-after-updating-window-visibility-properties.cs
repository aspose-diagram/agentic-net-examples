using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one window; add one if none exist.
                if (diagram.Windows.Count == 0)
                {
                    // Create a new window with default size and state.
                    Window newWindow = new Window();
                    newWindow.WindowState = WindowStateValue.Restored; // Default restored state.
                    newWindow.WindowWidth = 800;
                    newWindow.WindowHeight = 600;

                    // Add the new window to the diagram.
                    diagram.Windows.Add(newWindow);
                }

                // Update visibility properties for all windows in the diagram.
                foreach (Window win in diagram.Windows)
                {
                    // Show grid lines.
                    win.ShowGrid = BOOL.True;

                    // Show guides.
                    win.ShowGuides = BOOL.True;

                    // Show rulers.
                    win.ShowRulers = BOOL.True;

                    // Show page breaks.
                    win.ShowPageBreaks = BOOL.True;
                }

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}