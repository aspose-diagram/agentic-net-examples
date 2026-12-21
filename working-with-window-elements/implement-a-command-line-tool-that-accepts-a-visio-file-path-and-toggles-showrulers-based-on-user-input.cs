using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths.
        string inputPath = args.Length > 0 ? args[0] : "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Prompt the user for the desired ShowRulers setting.
        Console.Write("Set ShowRulers (true/false): ");
        string? answer = Console.ReadLine();
        string trimmed = string.IsNullOrWhiteSpace(answer) ? "true" : answer.Trim();
        bool showRulersBool = bool.TryParse(trimmed, out bool parsed) ? parsed : true;
        BOOL showRulersValue = showRulersBool ? BOOL.True : BOOL.False;

        // Load the diagram, apply the setting, and save the result.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one window; create one if necessary.
                if (diagram.Windows.Count == 0)
                {
                    Window newWindow = new Window();
                    newWindow.WindowType = WindowTypeValue.Drawing;
                    newWindow.WindowState = WindowStateValue.Restored;
                    diagram.Windows.Add(newWindow);
                }

                // Apply ShowRulers setting to all windows.
                foreach (Window window in diagram.Windows)
                {
                    window.ShowRulers = showRulersValue;
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}