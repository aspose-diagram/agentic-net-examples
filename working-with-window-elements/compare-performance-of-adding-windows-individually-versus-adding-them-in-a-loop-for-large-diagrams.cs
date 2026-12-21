using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Number of windows to add for the performance test
        int windowCount = 1000;

        // -------------------------------------------------
        // Test 1: Add windows individually (one by one)
        // -------------------------------------------------
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                Stopwatch sw = Stopwatch.StartNew();

                // Add each window separately
                for (int i = 0; i < windowCount; i++)
                {
                    Window w = new Window();
                    w.WindowType = WindowTypeValue.Drawing;
                    w.WindowState = WindowStateValue.Restored;
                    w.WindowWidth = 800;
                    w.WindowHeight = 600;
                    diagram.Windows.Add(w);
                }

                sw.Stop();
                Console.WriteLine($"Individual addition time: {sw.ElapsedMilliseconds} ms");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during individual window addition: {ex.Message}");
            return;
        }

        // -------------------------------------------------
        // Test 2: Add windows inside a loop (batch style)
        // -------------------------------------------------
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                Stopwatch sw = Stopwatch.StartNew();

                // Prepare windows in a loop and add them
                for (int i = 0; i < windowCount; i++)
                {
                    Window w = new Window();
                    w.WindowType = WindowTypeValue.Drawing;
                    w.WindowState = WindowStateValue.Restored;
                    w.WindowWidth = 800;
                    w.WindowHeight = 600;
                    diagram.Windows.Add(w);
                }

                sw.Stop();
                Console.WriteLine($"Loop addition time: {sw.ElapsedMilliseconds} ms");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during loop window addition: {ex.Message}");
            return;
        }
    }
}