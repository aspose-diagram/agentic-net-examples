using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    // Helper class to store original window settings for rollback
    private class WindowBackup
    {
        public int ID;
        public WindowTypeValue WindowType;
        public long WindowHeight;
        public long WindowWidth;
        public WindowStateValue WindowState;
        public BOOL ShowGrid;
        public BOOL ShowGuides;
        public BOOL ShowRulers;
        public BOOL ShowPageBreaks;
        public BOOL DynamicGridEnabled;
        public BOOL ShowConnectionPoints;
    }

    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;
        try
        {
            // Load the diagram from the input file
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Ensure there is at least one window to work with
        if (diagram.Windows.Count == 0)
        {
            var defaultWindow = new Window();
            defaultWindow.WindowType = WindowTypeValue.Drawing;
            defaultWindow.WindowState = WindowStateValue.Restored;
            defaultWindow.WindowWidth = 800;
            defaultWindow.WindowHeight = 600;
            diagram.Windows.Add(defaultWindow);
        }

        // Backup original window settings
        var backups = new List<WindowBackup>();
        foreach (Window win in diagram.Windows)
        {
            var backup = new WindowBackup
            {
                ID = win.ID,
                WindowType = win.WindowType,
                WindowHeight = win.WindowHeight,
                WindowWidth = win.WindowWidth,
                WindowState = win.WindowState,
                ShowGrid = win.ShowGrid,
                ShowGuides = win.ShowGuides,
                ShowRulers = win.ShowRulers,
                ShowPageBreaks = win.ShowPageBreaks,
                DynamicGridEnabled = win.DynamicGridEnabled,
                ShowConnectionPoints = win.ShowConnectionPoints
            };
            backups.Add(backup);
        }

        try
        {
            // Modify window settings as part of processing
            foreach (Window win in diagram.Windows)
            {
                win.ShowGrid = BOOL.False;
                win.ShowGuides = BOOL.False;
                win.ShowRulers = BOOL.False;
                win.ShowPageBreaks = BOOL.False;
                win.DynamicGridEnabled = BOOL.False;
                win.ShowConnectionPoints = BOOL.False;
            }

            // Example processing step: save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Log the error
            Console.Error.WriteLine($"Error during processing: {ex.Message}");

            // Rollback: restore original window settings
            for (int i = 0; i < diagram.Windows.Count && i < backups.Count; i++)
            {
                Window win = diagram.Windows[i];
                WindowBackup backup = backups[i];
                win.ID = backup.ID;
                win.WindowType = backup.WindowType;
                win.WindowHeight = backup.WindowHeight;
                win.WindowWidth = backup.WindowWidth;
                win.WindowState = backup.WindowState;
                win.ShowGrid = backup.ShowGrid;
                win.ShowGuides = backup.ShowGuides;
                win.ShowRulers = backup.ShowRulers;
                win.ShowPageBreaks = backup.ShowPageBreaks;
                win.DynamicGridEnabled = backup.DynamicGridEnabled;
                win.ShowConnectionPoints = backup.ShowConnectionPoints;
            }

            // Attempt to save the rolled-back diagram
            try
            {
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception saveEx)
            {
                Console.Error.WriteLine($"Failed to save after rollback: {saveEx.Message}");
            }
        }
        finally
        {
            // Dispose diagram if needed
            diagram?.Dispose();
        }
    }
}