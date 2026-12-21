using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for processed Visio files
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Desired window settings to apply
        WindowSettings desiredSettings = new WindowSettings
        {
            ShowGrid = BOOL.True,
            ShowGuides = BOOL.True,
            ShowRulers = BOOL.True,
            ShowPageBreaks = BOOL.True,
            DynamicGridEnabled = BOOL.True,
            ShowConnectionPoints = BOOL.True
        };

        // Cache to store already applied settings per window ID
        Dictionary<int, WindowSettings> settingsCache = new Dictionary<int, WindowSettings>();

        // Get all Visio files in the input folder
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in diagramFiles)
        {
            try
            {
                // Load the diagram
                Diagram diagram = new Diagram(inputPath);

                // Iterate over each window in the diagram
                foreach (Window window in diagram.Windows)
                {
                    // Apply settings using cache to avoid redundant assignments
                    ApplyWindowSettings(window, desiredSettings, settingsCache);
                }

                // Prepare output path preserving original file name
                string fileName = Path.GetFileName(inputPath);
                string outputPath = Path.Combine(outputFolder, fileName);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }

    // Applies desired settings to a window only when necessary, using a cache
    private static void ApplyWindowSettings(Window window, WindowSettings desired, Dictionary<int, WindowSettings> cache)
    {
        // Check if we already have cached settings for this window ID
        if (!cache.TryGetValue(window.ID, out WindowSettings cached))
        {
            // No cache entry – set all desired properties and cache them
            window.ShowGrid = desired.ShowGrid;
            window.ShowGuides = desired.ShowGuides;
            window.ShowRulers = desired.ShowRulers;
            window.ShowPageBreaks = desired.ShowPageBreaks;
            window.DynamicGridEnabled = desired.DynamicGridEnabled;
            window.ShowConnectionPoints = desired.ShowConnectionPoints;

            // Store a copy of the applied settings in the cache
            cache[window.ID] = new WindowSettings
            {
                ShowGrid = window.ShowGrid,
                ShowGuides = window.ShowGuides,
                ShowRulers = window.ShowRulers,
                ShowPageBreaks = window.ShowPageBreaks,
                DynamicGridEnabled = window.DynamicGridEnabled,
                ShowConnectionPoints = window.ShowConnectionPoints
            };
        }
        else
        {
            // Cache exists – update only properties that differ
            if (window.ShowGrid != desired.ShowGrid)
            {
                window.ShowGrid = desired.ShowGrid;
                cached.ShowGrid = desired.ShowGrid;
            }
            if (window.ShowGuides != desired.ShowGuides)
            {
                window.ShowGuides = desired.ShowGuides;
                cached.ShowGuides = desired.ShowGuides;
            }
            if (window.ShowRulers != desired.ShowRulers)
            {
                window.ShowRulers = desired.ShowRulers;
                cached.ShowRulers = desired.ShowRulers;
            }
            if (window.ShowPageBreaks != desired.ShowPageBreaks)
            {
                window.ShowPageBreaks = desired.ShowPageBreaks;
                cached.ShowPageBreaks = desired.ShowPageBreaks;
            }
            if (window.DynamicGridEnabled != desired.DynamicGridEnabled)
            {
                window.DynamicGridEnabled = desired.DynamicGridEnabled;
                cached.DynamicGridEnabled = desired.DynamicGridEnabled;
            }
            if (window.ShowConnectionPoints != desired.ShowConnectionPoints)
            {
                window.ShowConnectionPoints = desired.ShowConnectionPoints;
                cached.ShowConnectionPoints = desired.ShowConnectionPoints;
            }
        }
    }

    // Simple DTO to hold window BOOL settings
    private class WindowSettings
    {
        public BOOL ShowGrid { get; set; }
        public BOOL ShowGuides { get; set; }
        public BOOL ShowRulers { get; set; }
        public BOOL ShowPageBreaks { get; set; }
        public BOOL DynamicGridEnabled { get; set; }
        public BOOL ShowConnectionPoints { get; set; }
    }
}