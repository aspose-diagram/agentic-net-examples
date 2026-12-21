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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate over each window in the diagram
            foreach (Window window in diagram.Windows)
            {
                // Capture before states
                BOOL showGridBefore = window.ShowGrid;
                BOOL showGuidesBefore = window.ShowGuides;
                BOOL showRulersBefore = window.ShowRulers;
                BOOL showPageBreaksBefore = window.ShowPageBreaks;
                BOOL dynamicGridEnabledBefore = window.DynamicGridEnabled;
                BOOL showConnectionPointsBefore = window.ShowConnectionPoints;

                // Apply bulk visibility changes (set all to TRUE)
                window.ShowGrid = BOOL.True;
                window.ShowGuides = BOOL.True;
                window.ShowRulers = BOOL.True;
                window.ShowPageBreaks = BOOL.True;
                window.DynamicGridEnabled = BOOL.True;
                window.ShowConnectionPoints = BOOL.True;

                // Capture after states
                BOOL showGridAfter = window.ShowGrid;
                BOOL showGuidesAfter = window.ShowGuides;
                BOOL showRulersAfter = window.ShowRulers;
                BOOL showPageBreaksAfter = window.ShowPageBreaks;
                BOOL dynamicGridEnabledAfter = window.DynamicGridEnabled;
                BOOL showConnectionPointsAfter = window.ShowConnectionPoints;

                // Log before and after states
                Console.WriteLine($"Window ID: {window.ID}");
                Console.WriteLine($"  ShowGrid:    Before = {showGridBefore}, After = {showGridAfter}");
                Console.WriteLine($"  ShowGuides: Before = {showGuidesBefore}, After = {showGuidesAfter}");
                Console.WriteLine($"  ShowRulers: Before = {showRulersBefore}, After = {showRulersAfter}");
                Console.WriteLine($"  ShowPageBreaks: Before = {showPageBreaksBefore}, After = {showPageBreaksAfter}");
                Console.WriteLine($"  DynamicGridEnabled: Before = {dynamicGridEnabledBefore}, After = {dynamicGridEnabledAfter}");
                Console.WriteLine($"  ShowConnectionPoints: Before = {showConnectionPointsBefore}, After = {showConnectionPointsAfter}");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}